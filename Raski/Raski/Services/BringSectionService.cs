using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class BringSectionService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : IBringSectionService
{
    private static string CollectionPath(string tripId) => $"trips/{tripId}/bringSections";

    public async Task<IReadOnlyList<BringSection>> GetAsync(string tripId, CancellationToken ct = default)
    {
        var documents = await interop.QueryAsync<BringSectionDocument>(CollectionPath(tripId), ct: ct);

        return documents
            .Select(d => d.ToModel(tripId))
            .OrderBy(s => s.Order)
            .ThenBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public async Task<string> SaveAsync(BringSection section, CancellationToken ct = default)
    {
        var data = new Dictionary<string, object?>
        {
            ["name"] = section.Name.Trim(),
            ["order"] = section.Order,
            ["updatedAt"] = FirestoreFormat.UtcNow(),
            ["updatedByUid"] = authService.Current?.Uid ?? ""
        };

        if (string.IsNullOrEmpty(section.Id))
        {
            data["createdAt"] = FirestoreFormat.UtcNow();
            data["createdByUid"] = authService.Current?.Uid ?? "";

            var sectionId = await interop.AddDocumentAsync(CollectionPath(section.TripId), data, ct);
            activity.Log(section.TripId, new ActivityDraft(ActivityTypes.BringSectionCreated, sectionId, section.Name));
            return sectionId;
        }

        var path = $"{CollectionPath(section.TripId)}/{section.Id}";
        var before = await interop.TryGetDocumentPreferCacheAsync<BringSectionDocument>(path, ct);

        await interop.SetDocumentAsync(path, data, ct: ct);

        // Reordering saves every section; only a new name is worth logging.
        if (before?.Name is { } oldName && oldName.Trim() != section.Name.Trim())
        {
            activity.Log(section.TripId, new ActivityDraft(ActivityTypes.BringSectionRenamed, section.Id, section.Name, Items: [oldName]));
        }

        return section.Id;
    }

    public async Task DeleteAsync(string tripId, string sectionId, CancellationToken ct = default)
    {
        var path = $"{CollectionPath(tripId)}/{sectionId}";
        var before = await interop.TryGetDocumentPreferCacheAsync<BringSectionDocument>(path, ct);

        await interop.DeleteDocumentAsync(path, ct);

        if (before is not null)
        {
            activity.Log(tripId, new ActivityDraft(ActivityTypes.BringSectionDeleted, sectionId, before.Name ?? ""));
        }
    }
}
