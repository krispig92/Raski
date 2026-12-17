using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class TripDrinkService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : ITripDrinkService
{
    // A trip has exactly one shared drink list, so it lives in a fixed document.
    private static string DocumentPath(string tripId) => $"trips/{tripId}/drinks/default";

    public async Task<List<MealDrink>> GetAsync(string tripId, CancellationToken ct = default)
    {
        var document = await interop.GetDocumentAsync<TripDrinksDocument>(DocumentPath(tripId), ct);
        return document?.Drinks?.Select(d => d.ToModel()).ToList() ?? [];
    }

    public async Task SaveAsync(string tripId, IReadOnlyList<MealDrink> drinks, CancellationToken ct = default)
    {
        var before = await interop.TryGetDocumentPreferCacheAsync<TripDrinksDocument>(DocumentPath(tripId), ct);

        var items = drinks
            .Where(d => !string.IsNullOrWhiteSpace(d.Name))
            .Select(d => new
            {
                ingredientId = d.IngredientId,
                name = d.Name.Trim(),
                quantity = d.Quantity.Trim(),
                unit = UnitDefinition.Normalize(d.Unit),
                url = d.Url.Trim(),
                comment = d.Comment.Trim()
            })
            .ToArray();

        var data = new Dictionary<string, object?>
        {
            ["drinks"] = items,
            ["updatedAt"] = FirestoreFormat.UtcNow(),
            ["updatedByUid"] = authService.Current?.Uid ?? ""
        };

        await interop.SetDocumentAsync(DocumentPath(tripId), data, merge: false, ct: ct);

        var changes = ActivityDiff.Compare(
            ActivityDiff.Lines(before?.Drinks?.Select(d => d.ToModel()) ?? []),
            ActivityDiff.Lines(drinks));

        activity.Log(tripId, [.. ActivityDiff.List(changes, "drinks",
            ActivityTypes.TripDrinksAdded, ActivityTypes.TripDrinksRemoved, ActivityTypes.TripDrinksChanged)]);
    }
}
