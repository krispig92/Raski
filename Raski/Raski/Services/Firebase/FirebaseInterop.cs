using Microsoft.JSInterop;

namespace Raski.Services.Firebase;

/// <summary>
/// Thin typed wrapper around wwwroot/js/firebase-interop.js. The JS module is
/// loaded once and shared by every Firebase-backed service.
/// </summary>
public sealed class FirebaseInterop(IJSRuntime jsRuntime, FirebaseOptions options) : IAsyncDisposable
{
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private IJSObjectReference? _module;

    public FirebaseOptions Options { get; } = options;

    private async ValueTask<IJSObjectReference> GetModuleAsync(CancellationToken ct = default)
    {
        if (_module is not null)
        {
            return _module;
        }

        await _initLock.WaitAsync(ct);

        try
        {
            if (_module is null)
            {
                var module = await jsRuntime.InvokeAsync<IJSObjectReference>("import", ct, "./js/firebase-interop.js");

                await module.InvokeVoidAsync("initialize", ct, new
                {
                    apiKey = Options.ApiKey,
                    authDomain = Options.AuthDomain,
                    projectId = Options.ProjectId,
                    storageBucket = Options.StorageBucket,
                    messagingSenderId = Options.MessagingSenderId,
                    appId = Options.AppId
                });

                _module = module;
            }
        }
        finally
        {
            _initLock.Release();
        }

        return _module;
    }

    public async Task<TResult> InvokeAsync<TResult>(string identifier, CancellationToken ct, params object?[] args)
    {
        var module = await GetModuleAsync(ct);
        return await module.InvokeAsync<TResult>(identifier, ct, args);
    }

    public async Task InvokeVoidAsync(string identifier, CancellationToken ct, params object?[] args)
    {
        var module = await GetModuleAsync(ct);
        await module.InvokeVoidAsync(identifier, ct, args);
    }

    /* ------------------------------------------------------------ documents -- */

    public Task<T?> GetDocumentAsync<T>(string path, CancellationToken ct = default) =>
        InvokeAsync<T?>("getDocument", ct, path);

    /// <summary>Reads the document from the local Firestore cache only; null when it is not cached.</summary>
    public Task<T?> GetCachedDocumentAsync<T>(string path, CancellationToken ct = default) =>
        InvokeAsync<T?>("getCachedDocument", ct, path);

    /// <summary>
    /// Reads the local cache first and the server only when the document is not cached. Null when
    /// it cannot be read, e.g. offline, so a lookup on the side never fails the caller.
    /// </summary>
    public async Task<T?> TryGetDocumentPreferCacheAsync<T>(string path, CancellationToken ct = default) where T : class
    {
        try
        {
            return await GetCachedDocumentAsync<T>(path, ct) ?? await GetDocumentAsync<T>(path, ct);
        }
        catch (JSException)
        {
            return null;
        }
    }

    public Task SetDocumentAsync(string path, object data, bool merge = true, CancellationToken ct = default) =>
        InvokeVoidAsync("setDocument", ct, path, data, merge);

    public Task<string> AddDocumentAsync(string collectionPath, object data, CancellationToken ct = default) =>
        InvokeAsync<string>("addDocument", ct, collectionPath, data);

    public Task UpdateDocumentAsync(string path, object data, CancellationToken ct = default) =>
        InvokeVoidAsync("updateDocument", ct, path, data);

    public Task DeleteDocumentAsync(string path, CancellationToken ct = default) =>
        InvokeVoidAsync("deleteDocument", ct, path);

    public Task AddToArrayAsync(string path, string field, string value, CancellationToken ct = default) =>
        InvokeVoidAsync("addToArray", ct, path, field, value);

    public Task RemoveFromArrayAsync(string path, string field, string value, CancellationToken ct = default) =>
        InvokeVoidAsync("removeFromArray", ct, path, field, value);

    public Task BatchSetAsync(IEnumerable<FirestoreWrite> writes, CancellationToken ct = default) =>
        InvokeVoidAsync("batchSet", ct, writes.ToArray());

    /// <summary>Adds the documents with generated ids in one atomic batch.</summary>
    public Task AddDocumentsAsync(string collectionPath, IEnumerable<object> documents, CancellationToken ct = default) =>
        InvokeVoidAsync("addDocuments", ct, collectionPath, documents.ToArray());

    public Task BatchDeleteAsync(IEnumerable<string> paths, CancellationToken ct = default) =>
        InvokeVoidAsync("batchDelete", ct, paths.ToArray());

    public Task<List<T>> QueryAsync<T>(string collectionPath, FirestoreQuery? query = null, CancellationToken ct = default) =>
        InvokeAsync<List<T>>("queryCollection", ct, collectionPath, query);

    /// <summary>Queries all collections with the id, e.g. every trip's activity.</summary>
    public Task<List<T>> QueryCollectionGroupAsync<T>(string collectionId, FirestoreQuery? query = null, CancellationToken ct = default) =>
        InvokeAsync<List<T>>("queryCollectionGroup", ct, collectionId, query);

    /* -------------------------------------------------------------- startup -- */

    /// <summary>Records a startup step, in milliseconds since navigation start.</summary>
    public Task MarkStartupAsync(string label) =>
        InvokeVoidAsync("markStartup", CancellationToken.None, label);

    /// <summary>Writes the recorded startup steps to the browser console, once per page load.</summary>
    public Task LogStartupAsync() =>
        InvokeVoidAsync("logStartup", CancellationToken.None);

    /* ----------------------------------------------------------- listeners -- */

    public Task<string> ObserveCollectionAsync<T>(
        string collectionPath,
        FirestoreQuery? query,
        DotNetObjectReference<T> callbackTarget,
        string methodName,
        CancellationToken ct = default) where T : class =>
        InvokeAsync<string>("observeCollection", ct, collectionPath, query, callbackTarget, methodName);

    public async Task UnsubscribeAsync(string handle)
    {
        if (_module is null || string.IsNullOrEmpty(handle))
        {
            return;
        }

        try
        {
            await _module.InvokeVoidAsync("unsubscribe", handle);
        }
        catch (JSDisconnectedException)
        {
            // The browser context is gone; nothing left to unsubscribe.
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
            }
        }

        _initLock.Dispose();
    }
}
