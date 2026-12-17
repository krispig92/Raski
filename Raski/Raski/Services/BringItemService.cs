using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class BringItemService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : IBringItemService
{
    // One document per item so members editing different items never overwrite each other.
    private static string CollectionPath(string tripId) => $"trips/{tripId}/bringItems";

    public async Task<IReadOnlyList<BringItem>> GetAsync(string tripId, CancellationToken ct = default)
    {
        var documents = await interop.QueryAsync<BringItemDocument>(CollectionPath(tripId), ct: ct);

        return documents
            .Select(d => d.ToModel(tripId))
            .OrderBy(i => i.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public async Task<string> SaveAsync(BringItem item, CancellationToken ct = default)
    {
        var data = new Dictionary<string, object?>
        {
            ["name"] = item.Name.Trim(),
            ["sectionId"] = item.SectionId,
            ["quantity"] = item.Quantity < 1 ? 1 : item.Quantity,
            ["responsibleUid"] = item.ResponsibleUid,
            ["responsibleName"] = item.ResponsibleName.Trim(),
            ["updatedAt"] = FirestoreFormat.UtcNow(),
            ["updatedByUid"] = authService.Current?.Uid ?? ""
        };

        if (string.IsNullOrEmpty(item.Id))
        {
            data["createdAt"] = FirestoreFormat.UtcNow();
            data["createdByUid"] = authService.Current?.Uid ?? "";

            var itemId = await interop.AddDocumentAsync(CollectionPath(item.TripId), data, ct);
            LogChanges(null, item, itemId);
            return itemId;
        }

        var path = $"{CollectionPath(item.TripId)}/{item.Id}";
        var before = await interop.TryGetDocumentPreferCacheAsync<BringItemDocument>(path, ct);

        await interop.SetDocumentAsync(path, data, ct: ct);

        if (before is not null)
        {
            LogChanges(before.ToModel(item.TripId), item, item.Id);
        }

        return item.Id;
    }

    public async Task DeleteAsync(string tripId, string itemId, CancellationToken ct = default)
    {
        var path = $"{CollectionPath(tripId)}/{itemId}";
        var before = (await interop.TryGetDocumentPreferCacheAsync<BringItemDocument>(path, ct))?.ToModel(tripId);

        await interop.DeleteDocumentAsync(path, ct);

        if (before is not null)
        {
            activity.Log(tripId, async () =>
                [new ActivityDraft(ActivityTypes.BringDeleted, itemId, before.Name, await SectionNameAsync(tripId, before.SectionId))]);
        }
    }

    private void LogChanges(BringItem? before, BringItem after, string itemId)
    {
        var name = after.Name.Trim();
        var quantity = after.Quantity < 1 ? 1 : after.Quantity;
        var detailsChanged = before is not null
            && (before.Name.Trim() != name || before.Quantity != quantity || before.SectionId != after.SectionId);
        var responsibleChanged = before is null
            ? after.HasResponsible
            : before.ResponsibleUid != after.ResponsibleUid || before.ResponsibleName.Trim() != after.ResponsibleName.Trim();

        if (before is not null && !detailsChanged && !responsibleChanged)
        {
            return;
        }

        activity.Log(after.TripId, async () =>
        {
            var section = await SectionNameAsync(after.TripId, after.SectionId);
            var drafts = new List<ActivityDraft>();

            if (before is null)
            {
                drafts.Add(new(ActivityTypes.BringAdded, itemId, name, section));
            }
            else if (detailsChanged)
            {
                drafts.Add(new(ActivityTypes.BringUpdated, itemId, name, section));
            }

            if (responsibleChanged)
            {
                drafts.Add(new(ActivityTypes.BringResponsibleChanged, itemId, name, section,
                    after.HasResponsible ? [after.ResponsibleName] : []));
            }

            return drafts;
        });
    }

    // Empty for the default list, which the text calls "Vem tar med".
    private async Task<string> SectionNameAsync(string tripId, string sectionId) =>
        string.IsNullOrEmpty(sectionId)
            ? ""
            : (await interop.TryGetDocumentPreferCacheAsync<BringSectionDocument>($"trips/{tripId}/bringSections/{sectionId}"))?.Name ?? "";
}
