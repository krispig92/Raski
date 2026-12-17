using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class BreakfastService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : IBreakfastService
{
    // A trip has exactly one breakfast, so it lives in a fixed document.
    private static string DocumentPath(string tripId) => $"trips/{tripId}/breakfast/default";

    public async Task<Breakfast> GetAsync(string tripId, CancellationToken ct = default)
    {
        var document = await interop.GetDocumentAsync<BreakfastDocument>(DocumentPath(tripId), ct);
        return document?.ToModel(tripId) ?? new Breakfast { TripId = tripId };
    }

    public async Task SaveAsync(Breakfast breakfast, CancellationToken ct = default)
    {
        var path = DocumentPath(breakfast.TripId);
        var before = await interop.TryGetDocumentPreferCacheAsync<BreakfastDocument>(path, ct);

        var ingredients = breakfast.Ingredients
            .Where(i => !string.IsNullOrWhiteSpace(i.Name))
            .Select(i => new
            {
                ingredientId = i.IngredientId,
                name = i.Name.Trim(),
                amount = (double)i.Amount,
                unit = UnitDefinition.Normalize(i.Unit),
                scope = i.Scope.ToFirestore()
            })
            .ToArray();

        var data = new Dictionary<string, object?>
        {
            ["ingredients"] = ingredients,
            ["updatedAt"] = FirestoreFormat.UtcNow(),
            ["updatedByUid"] = authService.Current?.Uid ?? ""
        };

        await interop.SetDocumentAsync(path, data, merge: false, ct: ct);

        var changes = ActivityDiff.Compare(
            ActivityDiff.Lines(before?.ToModel(breakfast.TripId).Ingredients ?? []),
            ActivityDiff.Lines(breakfast.Ingredients));

        activity.Log(breakfast.TripId, [.. ActivityDiff.List(changes, "breakfast",
            ActivityTypes.BreakfastAdded, ActivityTypes.BreakfastRemoved, ActivityTypes.BreakfastChanged)]);
    }
}
