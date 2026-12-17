using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Microsoft.JSInterop;
using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

public sealed class MealService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : IMealService
{
    private static string CollectionPath(string tripId) => $"trips/{tripId}/meals";

    public async IAsyncEnumerable<IReadOnlyList<Meal>> ObserveMeals(
        string tripId,
        [EnumeratorCancellation] CancellationToken ct)
    {
        // Only the latest snapshot matters, so a dropping single-item channel keeps
        // memory flat even if the UI renders slower than updates arrive.
        var channel = Channel.CreateBounded<IReadOnlyList<Meal>>(
            new BoundedChannelOptions(1)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = true
            });

        await using var bridge = new MealSnapshotBridge(tripId, channel.Writer);
        using var selfRef = DotNetObjectReference.Create(bridge);

        var handle = await interop.ObserveCollectionAsync(
            CollectionPath(tripId),
            new FirestoreQuery { OrderBy = "date" },
            selfRef,
            nameof(MealSnapshotBridge.OnSnapshotAsync),
            ct);

        try
        {
            await foreach (var snapshot in channel.Reader.ReadAllAsync(ct))
            {
                yield return snapshot;
            }
        }
        finally
        {
            await interop.UnsubscribeAsync(handle);
        }
    }

    public async Task<IReadOnlyList<Meal>> GetMealsAsync(string tripId, CancellationToken ct = default)
    {
        var documents = await interop.QueryAsync<MealDocument>(
            CollectionPath(tripId), new FirestoreQuery { OrderBy = "date" }, ct);

        return documents.Select(d => d.ToModel(tripId)).ToList();
    }

    public async Task<string> SaveAsync(Meal meal, CancellationToken ct = default)
    {
        // Ingredients are embedded so the whole shopping list can be built from a
        // single query, and they are always edited together with the meal anyway.
        var ingredients = meal.Ingredients
            .Where(i => !string.IsNullOrWhiteSpace(i.Name))
            .Select(i => new
            {
                ingredientId = i.IngredientId,
                name = i.Name.Trim(),
                amount = (double)i.Amount,
                unit = UnitDefinition.Normalize(i.Unit)
            })
            .ToArray();

        var drinks = meal.Drinks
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

        var responsibles = meal.Responsibles
            .Where(r => r.Key.Length > 0)
            .DistinctBy(r => r.Key)
            .Select(r => new { uid = r.Uid, name = r.Name.Trim() })
            .ToArray();

        var data = new Dictionary<string, object?>
        {
            ["date"] = FirestoreFormat.ToIso(meal.Date),
            ["type"] = meal.Type.ToFirestore(),
            ["title"] = meal.Title.Trim(),
            // The first responsible is also kept in the old fields for clients that predate the list.
            ["responsibleUid"] = responsibles.FirstOrDefault()?.uid ?? "",
            ["responsibleName"] = responsibles.FirstOrDefault()?.name ?? "",
            ["responsibles"] = responsibles,
            ["recipeUrl"] = meal.RecipeUrl.Trim(),
            ["comment"] = meal.Comment.Trim(),
            ["ingredients"] = ingredients,
            ["drinks"] = drinks
        };

        if (string.IsNullOrEmpty(meal.Id))
        {
            data["createdAt"] = FirestoreFormat.UtcNow();
            data["createdByUid"] = authService.Current?.Uid ?? "";

            var mealId = await interop.AddDocumentAsync(CollectionPath(meal.TripId), data, ct);
            activity.Log(meal.TripId, [.. ActivityDiff.Meal(null, WithId(meal, mealId))]);
            return mealId;
        }

        var path = $"{CollectionPath(meal.TripId)}/{meal.Id}";
        var before = await interop.TryGetDocumentPreferCacheAsync<MealDocument>(path, ct);

        await interop.SetDocumentAsync(path, data, ct: ct);

        if (before is not null)
        {
            activity.Log(meal.TripId, [.. ActivityDiff.Meal(before.ToModel(meal.TripId), meal)]);
        }

        return meal.Id;
    }

    private static Meal WithId(Meal meal, string id) => new()
    {
        Id = id,
        TripId = meal.TripId,
        Date = meal.Date,
        Type = meal.Type,
        Title = meal.Title,
        Responsibles = meal.Responsibles,
        RecipeUrl = meal.RecipeUrl,
        Comment = meal.Comment,
        Ingredients = meal.Ingredients,
        Drinks = meal.Drinks
    };

    public async Task DeleteAsync(string tripId, string mealId, CancellationToken ct = default)
    {
        var path = $"{CollectionPath(tripId)}/{mealId}";
        var before = (await interop.TryGetDocumentPreferCacheAsync<MealDocument>(path, ct))?.ToModel(tripId);

        await interop.DeleteDocumentAsync(path, ct);

        if (before is not null)
        {
            activity.Log(tripId, new ActivityDraft(
                ActivityTypes.MealDeleted, mealId, before.Title, ActivityText.MealContext(before.Type, before.Date)));
        }
    }
}

/// <summary>
/// Bridges the JS onSnapshot callback into the channel consumed by ObserveMeals.
/// Must be public so the JS interop layer can invoke it.
/// </summary>
public sealed class MealSnapshotBridge(string tripId, ChannelWriter<IReadOnlyList<Meal>> writer) : IAsyncDisposable
{
    [JSInvokable]
    public Task OnSnapshotAsync(List<MealDocumentPayload> documents)
    {
        var meals = documents
            .Select(d => d.ToMeal(tripId))
            .OrderBy(m => m.Date)
            .ThenBy(m => m.Type)
            .ToList();

        writer.TryWrite(meals);
        return Task.CompletedTask;
    }

    [JSInvokable]
    public Task OnSnapshotAsyncError(string message)
    {
        writer.TryComplete(new InvalidOperationException(message));
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        writer.TryComplete();
        return ValueTask.CompletedTask;
    }
}
