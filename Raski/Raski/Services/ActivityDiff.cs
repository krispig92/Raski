using System.Globalization;
using Raski.Models;

namespace Raski.Services;

/// <summary>Turns a before and after state into activity drafts (B-098).</summary>
internal static class ActivityDiff
{
    /// <summary>A row in a list such as a meal's ingredients: what identifies it, its name and its amount.</summary>
    public sealed record Line(string Key, string Name, string Signature);

    public sealed record LineChanges(List<string> Added, List<string> Removed, List<string> Changed)
    {
        public bool IsEmpty => Added.Count == 0 && Removed.Count == 0 && Changed.Count == 0;
    }

    public static LineChanges Compare(IEnumerable<Line> before, IEnumerable<Line> after)
    {
        var old = Index(before);
        var current = Index(after);

        return new(
            [.. current.Where(c => !old.ContainsKey(c.Key)).Select(c => c.Value.Name)],
            [.. old.Where(o => !current.ContainsKey(o.Key)).Select(o => o.Value.Name)],
            [.. current.Where(c => old.TryGetValue(c.Key, out var o) && o.Signature != c.Value.Signature).Select(c => c.Value.Name)]);
    }

    // The same ingredient twice on one meal counts as one line with both amounts.
    private static Dictionary<string, Line> Index(IEnumerable<Line> lines) =>
        lines
            .Where(l => l.Name.Trim().Length > 0)
            .GroupBy(l => l.Key, StringComparer.Ordinal)
            .ToDictionary(
                g => g.Key,
                g => new Line(g.Key, g.First().Name.Trim(), string.Join('|', g.Select(l => l.Signature))),
                StringComparer.Ordinal);

    // By name rather than ingredient id: a row typed in gets its id only when it is saved.
    private static string Key(string name) => name.Trim().ToLowerInvariant();

    private static string Amount(decimal amount) => amount.ToString(CultureInfo.InvariantCulture);

    public static IEnumerable<Line> Lines(IEnumerable<MealIngredient> ingredients) =>
        ingredients.Select(i => new Line(Key(i.Name), i.Name, $"{Amount(i.Amount)} {UnitDefinition.Normalize(i.Unit)}"));

    public static IEnumerable<Line> Lines(IEnumerable<BreakfastIngredient> ingredients) =>
        ingredients.Select(i => new Line(Key(i.Name), i.Name, $"{Amount(i.Amount)} {UnitDefinition.Normalize(i.Unit)} {i.Scope}"));

    public static IEnumerable<Line> Lines(IEnumerable<MealDrink> drinks) =>
        drinks.Select(d => new Line(
            Key(d.Name),
            d.Name,
            string.Join('|', d.Quantity.Trim(), UnitDefinition.Normalize(d.Unit), d.Url.Trim(), d.Comment.Trim())));

    /// <summary>Drafts for a saved meal; <paramref name="before"/> is null for a new meal.</summary>
    public static List<ActivityDraft> Meal(Meal? before, Meal after)
    {
        var title = after.Title.Trim();
        var context = ActivityText.MealContext(after.Type, after.Date);
        var drafts = new List<ActivityDraft>();

        ActivityDraft Draft(string type, IReadOnlyList<string>? items = null) =>
            new(type, after.Id, title, context, items);

        if (before is null)
        {
            drafts.Add(Draft(ActivityTypes.MealCreated));
        }
        else
        {
            var fields = new List<string>();

            if (before.Title.Trim() != title)
            {
                fields.Add($"namnet från {before.Title.Trim()}");
            }

            if (before.Date != after.Date)
            {
                fields.Add($"dag från {before.Date.ToString("ddd d/M", CultureInfo.GetCultureInfo("sv-SE"))}");
            }

            if (before.Type != after.Type)
            {
                fields.Add("typ av måltid");
            }

            if (before.RecipeUrl.Trim() != after.RecipeUrl.Trim())
            {
                fields.Add("recept");
            }

            if (before.Comment.Trim() != after.Comment.Trim())
            {
                fields.Add("kommentar");
            }

            if (fields.Count > 0)
            {
                drafts.Add(Draft(ActivityTypes.MealUpdated, fields));
            }
        }

        var ingredients = Compare(Lines(before?.Ingredients ?? []), Lines(after.Ingredients));
        AddIfAny(drafts, ingredients.Added, items => Draft(ActivityTypes.MealIngredientsAdded, items));
        AddIfAny(drafts, ingredients.Removed, items => Draft(ActivityTypes.MealIngredientsRemoved, items));
        AddIfAny(drafts, ingredients.Changed, items => Draft(ActivityTypes.MealIngredientsChanged, items));

        var drinks = Compare(Lines(before?.Drinks ?? []), Lines(after.Drinks));
        AddIfAny(drafts, drinks.Added, items => Draft(ActivityTypes.MealDrinksAdded, items));
        AddIfAny(drafts, drinks.Removed, items => Draft(ActivityTypes.MealDrinksRemoved, items));
        AddIfAny(drafts, drinks.Changed, items => Draft(ActivityTypes.MealDrinksChanged, items));

        var oldResponsibles = (before?.ResponsibleKeys ?? []).Order(StringComparer.Ordinal);
        var newResponsibles = after.ResponsibleKeys.Order(StringComparer.Ordinal);

        if (!oldResponsibles.SequenceEqual(newResponsibles))
        {
            drafts.Add(Draft(ActivityTypes.MealResponsiblesChanged, [.. after.Responsibles.Select(r => r.Name.Trim())]));
        }

        return drafts;
    }

    /// <summary>Drafts for a list without its own name, such as the breakfast or the trip's drinks.</summary>
    public static List<ActivityDraft> List(LineChanges changes, string targetId, string added, string removed, string changed)
    {
        var drafts = new List<ActivityDraft>();
        AddIfAny(drafts, changes.Added, items => new(added, targetId, Items: items));
        AddIfAny(drafts, changes.Removed, items => new(removed, targetId, Items: items));
        AddIfAny(drafts, changes.Changed, items => new(changed, targetId, Items: items));
        return drafts;
    }

    private static void AddIfAny(List<ActivityDraft> drafts, List<string> items, Func<IReadOnlyList<string>, ActivityDraft> create)
    {
        if (items.Count > 0)
        {
            drafts.Add(create(items));
        }
    }
}
