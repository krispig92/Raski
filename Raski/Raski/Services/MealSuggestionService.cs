using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class MealSuggestionService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : IMealSuggestionService
{
    // Kept apart from meals so suggestions never reach the shopping list or day views.
    private static string CollectionPath(string tripId) => $"trips/{tripId}/suggestions";

    public async Task<IReadOnlyList<MealSuggestion>> GetAsync(string tripId, CancellationToken ct = default)
    {
        var documents = await interop.QueryAsync<MealSuggestionDocument>(CollectionPath(tripId), ct: ct);

        return documents
            .Select(d => d.ToModel(tripId))
            .OrderBy(s => s.Title, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public async Task<string> SaveAsync(MealSuggestion suggestion, CancellationToken ct = default)
    {
        var data = new Dictionary<string, object?>
        {
            ["title"] = suggestion.Title.Trim(),
            ["recipeUrl"] = suggestion.RecipeUrl.Trim(),
            ["comment"] = suggestion.Comment.Trim(),
            ["updatedAt"] = FirestoreFormat.UtcNow(),
            ["updatedByUid"] = authService.Current?.Uid ?? ""
        };

        if (string.IsNullOrEmpty(suggestion.Id))
        {
            data["createdAt"] = FirestoreFormat.UtcNow();
            data["createdByUid"] = authService.Current?.Uid ?? "";

            var suggestionId = await interop.AddDocumentAsync(CollectionPath(suggestion.TripId), data, ct);
            activity.Log(suggestion.TripId, new ActivityDraft(ActivityTypes.SuggestionCreated, suggestionId, suggestion.Title));
            return suggestionId;
        }

        var path = $"{CollectionPath(suggestion.TripId)}/{suggestion.Id}";
        var before = (await interop.TryGetDocumentPreferCacheAsync<MealSuggestionDocument>(path, ct))?.ToModel(suggestion.TripId);

        await interop.SetDocumentAsync(path, data, ct: ct);

        if (before is not null
            && (before.Title.Trim() != suggestion.Title.Trim()
                || before.RecipeUrl.Trim() != suggestion.RecipeUrl.Trim()
                || before.Comment.Trim() != suggestion.Comment.Trim()))
        {
            activity.Log(suggestion.TripId, new ActivityDraft(ActivityTypes.SuggestionUpdated, suggestion.Id, suggestion.Title));
        }

        return suggestion.Id;
    }

    public async Task DeleteAsync(string tripId, string suggestionId, CancellationToken ct = default)
    {
        var path = $"{CollectionPath(tripId)}/{suggestionId}";
        var before = await interop.TryGetDocumentPreferCacheAsync<MealSuggestionDocument>(path, ct);

        await interop.DeleteDocumentAsync(path, ct);

        if (before is not null)
        {
            activity.Log(tripId, new ActivityDraft(ActivityTypes.SuggestionDeleted, suggestionId, before.Title ?? ""));
        }
    }
}
