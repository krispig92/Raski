using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class ErrorReportingService(
    FirebaseInterop interop,
    IAuthService authService,
    IJSRuntime jsRuntime,
    NavigationManager navigation) : IErrorReportingService, IAsyncDisposable
{
    private const string ReportsCollection = "errorReports";
    private const string GroupsCollection = "errorGroups";

    // One occurrence per error and session is enough to count users, and the cap keeps a crash
    // loop from flooding Firestore.
    private const int MaxReportsPerSession = 25;

    // Errors before sign-in wait here; the rules only accept reports from signed-in users.
    private const int MaxPending = 10;

    // The admin view groups client-side; at Raski's volume this covers far more than its longest period.
    private const int MaxLoaded = 3000;

    private readonly Lock _lock = new();
    private readonly HashSet<string> _reported = [];
    private readonly List<ReportWrite> _pending = [];
    private DotNetObjectReference<ErrorReportingService>? _selfRef;
    private bool _initialized;

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        authService.StateChanged += SendPending;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        SendPending();

        _selfRef = DotNetObjectReference.Create(this);

        try
        {
            await jsRuntime.InvokeVoidAsync("raskiErrorCapture.connect", ct, _selfRef);
        }
        catch (JSException)
        {
            // An index.html cached from before the capture script existed; .NET errors still work.
        }
    }

    public void Report(Exception exception, string member = "", string file = "")
    {
        var component = Path.GetFileNameWithoutExtension(file);
        var context = string.IsNullOrEmpty(component) ? member : $"{component}.{member}";

        // The stack of a caught exception points into the service or JS interop, so where it was
        // caught tells the failures apart better.
        ReportException(ErrorSource.Caught, exception, context, context);
    }

    public void ReportUnhandled(Exception exception, string context) =>
        ReportException(ErrorSource.Unhandled, exception, context, null);

    [JSInvokable]
    public void OnJsError(JsErrorPayload payload)
    {
        try
        {
            var stack = payload.Stack ?? "";
            var location = ErrorFingerprint.TopFrame(stack);

            Enqueue(
                ErrorSource.JavaScript,
                string.IsNullOrWhiteSpace(payload.Name) ? "Error" : payload.Name,
                payload.Message ?? "",
                stack,
                payload.Kind == "rejection" ? "unhandledrejection" : "onerror",
                location.Length > 0 ? location : payload.File ?? "",
                payload.Route,
                payload.OccurredAt);
        }
        catch (Exception)
        {
            // Reporting must never cause errors of its own.
        }
    }

    public async Task<IReadOnlyList<ErrorGroup>> GetGroupsAsync(DateTimeOffset since, CancellationToken ct = default)
    {
        var query = new FirestoreQuery
        {
            Where = [FirestoreFilter.GreaterOrEqual("createdAt", since.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture))],
            OrderBy = "createdAt",
            Descending = true,
            Limit = MaxLoaded
        };

        var reportsTask = interop.QueryAsync<ErrorReportDocument>(ReportsCollection, query, ct);
        var groupsTask = interop.QueryAsync<ErrorGroupDocument>(GroupsCollection, null, ct);
        await Task.WhenAll(reportsTask, groupsTask);

        var resolutions = groupsTask.Result.ToDictionary(g => g.Id, g => g.ToResolution());

        return [.. reportsTask.Result
            .Select(d => d.ToModel())
            .GroupBy(r => r.Fingerprint)
            .Select(g => new ErrorGroup
            {
                Fingerprint = g.Key,
                Occurrences = [.. g.OrderByDescending(r => r.CreatedAt ?? DateTimeOffset.MinValue)],
                Resolution = resolutions.GetValueOrDefault(g.Key)
            })
            .OrderByDescending(g => g.Count)
            .ThenByDescending(g => g.LastSeen ?? DateTimeOffset.MinValue)];
    }

    public async Task<ErrorResolution> ResolveAsync(string fingerprint, CancellationToken ct = default)
    {
        var admin = authService.Current ?? throw new InvalidOperationException("Ingen inloggad användare.");
        var resolution = new ErrorResolution(DateTimeOffset.UtcNow, AppInfo.Version);

        await interop.SetDocumentAsync($"{GroupsCollection}/{fingerprint}", new
        {
            resolvedAt = resolution.ResolvedAt.ToString("O", CultureInfo.InvariantCulture),
            resolvedVersion = resolution.ResolvedVersion,
            resolvedByUid = admin.Uid
        }, merge: false, ct);

        return resolution;
    }

    public Task ReopenAsync(string fingerprint, CancellationToken ct = default) =>
        interop.DeleteDocumentAsync($"{GroupsCollection}/{fingerprint}", ct);

    public async Task DeleteAsync(string fingerprint, CancellationToken ct = default)
    {
        var query = new FirestoreQuery { Where = [FirestoreFilter.Equal("fingerprint", fingerprint)] };
        var reports = await interop.QueryAsync<ErrorReportDocument>(ReportsCollection, query, ct);

        await interop.BatchDeleteAsync(
            [.. reports.Select(r => $"{ReportsCollection}/{r.Id}"), $"{GroupsCollection}/{fingerprint}"],
            ct);
    }

    private void ReportException(ErrorSource source, Exception exception, string context, string? location)
    {
        try
        {
            if (exception is OperationCanceledException or JSDisconnectedException or ObjectDisposedException)
            {
                // Navigating away or closing the app, not a fault.
                return;
            }

            if (exception is AggregateException { InnerExceptions.Count: 1 } aggregate)
            {
                exception = aggregate.InnerExceptions[0];
            }

            location ??= ErrorFingerprint.TopFrame(exception.StackTrace ?? "");

            Enqueue(
                source,
                exception.GetType().FullName ?? exception.GetType().Name,
                exception.Message,
                exception.ToString(),
                context,
                location.Length > 0 ? location : context,
                null,
                null);
        }
        catch (Exception)
        {
            // Reporting must never cause errors of its own.
        }
    }

    private void Enqueue(
        ErrorSource source,
        string type,
        string message,
        string stack,
        string context,
        string location,
        string? route,
        string? occurredAt)
    {
        var isNetwork = ErrorFingerprint.IsNetworkFailure(message);
        var fingerprint = isNetwork
            ? ErrorFingerprint.ComputeNetwork(source, location)
            : ErrorFingerprint.Compute(source, type, message, location);

        lock (_lock)
        {
            if (_reported.Count >= MaxReportsPerSession || !_reported.Add(fingerprint))
            {
                return;
            }
        }

        var report = new ReportWrite
        {
            Fingerprint = fingerprint,
            Source = ErrorReportDocument.ToFirestore(source),
            Category = isNetwork ? ErrorReportDocument.ToFirestore(ErrorCategory.Network) : null,
            Type = Truncate(type, 200),
            Message = Truncate(ErrorFingerprint.Scrub(message), 2000),
            Stack = Truncate(ErrorFingerprint.Scrub(stack), 8000),
            Context = Truncate(context, 200),
            Route = Truncate(route ?? CurrentRoute(), 300),
            Version = Truncate(AppInfo.Version, 50),
            CreatedAt = DateTimeOffset.TryParse(occurredAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at)
                ? at.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture)
                : FirestoreFormat.UtcNow()
        };

        if (authService.Current?.Uid is { } uid)
        {
            _ = SendAsync(report, uid);
            return;
        }

        lock (_lock)
        {
            if (_pending.Count < MaxPending)
            {
                _pending.Add(report);
            }
        }
    }

    private void SendPending()
    {
        if (authService.Current?.Uid is not { } uid)
        {
            return;
        }

        ReportWrite[] ready;

        lock (_lock)
        {
            ready = [.. _pending];
            _pending.Clear();
        }

        foreach (var report in ready)
        {
            _ = SendAsync(report, uid);
        }
    }

    private async Task SendAsync(ReportWrite report, string uid)
    {
        try
        {
            report.Uid = uid;
            await interop.InvokeVoidAsync("addErrorReport", CancellationToken.None, ReportsCollection, report);
        }
        catch (Exception)
        {
            // Reporting must never cause errors of its own; a lost report is acceptable.
        }
    }

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e) =>
        ReportUnhandled(e.Exception, "UnobservedTaskException");

    // Without the query string, which may carry tokens or personal data.
    private string CurrentRoute()
    {
        var path = navigation.ToBaseRelativePath(navigation.Uri).Split('?', '#')[0];
        return $"/{path}";
    }

    // Never splits a surrogate pair, which would make the string invalid for Firestore.
    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength
            ? value
            : value[..(char.IsHighSurrogate(value[maxLength - 1]) ? maxLength - 1 : maxLength)];

    public ValueTask DisposeAsync()
    {
        authService.StateChanged -= SendPending;
        TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;
        _selfRef?.Dispose();
        return ValueTask.CompletedTask;
    }

    // Serialized camelCase by JS interop; the security rules validate every field.
    private sealed class ReportWrite
    {
        public string Fingerprint { get; init; } = "";
        public string Source { get; init; } = "";

        // Left out for ordinary errors, like reports from before categories existed.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Category { get; init; }

        public string Type { get; init; } = "";
        public string Message { get; init; } = "";
        public string Stack { get; init; } = "";
        public string Context { get; init; } = "";
        public string Route { get; init; } = "";
        public string Version { get; init; } = "";
        public string Uid { get; set; } = "";
        public string CreatedAt { get; init; } = "";
    }
}

/// <summary>A JavaScript error from wwwroot/js/error-capture.js. Public because <c>[JSInvokable]</c> requires it.</summary>
public sealed class JsErrorPayload
{
    [JsonPropertyName("kind")] public string? Kind { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("message")] public string? Message { get; set; }
    [JsonPropertyName("stack")] public string? Stack { get; set; }
    [JsonPropertyName("file")] public string? File { get; set; }
    [JsonPropertyName("route")] public string? Route { get; set; }
    [JsonPropertyName("occurredAt")] public string? OccurredAt { get; set; }
}
