namespace Raski.Models;

public sealed record AmountPerUnit(string Unit, decimal Amount);

/// <summary>The shared state of a shopping list row: whether it is bought and which car buys it.</summary>
public sealed record ShoppingItemState(bool Checked, string CarId);

/// <summary>One meal's contribution to a shopping list row, used for filtering by meal category or responsible.</summary>
public sealed record ShoppingListSource(
    string Category,
    IReadOnlyList<MealResponsible> Responsibles,
    string Unit,
    decimal Amount)
{
    public bool HasResponsible(string key) => Responsibles.Any(r => r.Key == key);
}

/// <summary>
/// What a shopping list row is bought for on this trip. Unlike ingredient tags, which are
/// global, the category comes from the meal the ingredient is used in.
/// </summary>
public static class MealCategories
{
    public const string Breakfast = "breakfast";
    public const string Lunch = "lunch";
    public const string PreDinnerSnacks = "preDinnerSnacks";
    public const string Starter = "starter";
    public const string Dinner = "dinner";
    public const string Dessert = "dessert";
    public const string Other = "other";
    public const string Drinks = "drinks";
    public const string Snacks = "snacks";
    public const string Extras = "extras";

    /// <summary>In the order they are offered as filters.</summary>
    public static readonly IReadOnlyList<string> All =
        [Breakfast, Lunch, PreDinnerSnacks, Starter, Dinner, Dessert, Other, Drinks, Snacks, Extras];

    public static string For(MealType type) => type switch
    {
        MealType.Lunch => Lunch,
        MealType.PreDinnerSnacks => PreDinnerSnacks,
        MealType.Starter => Starter,
        MealType.Dessert => Dessert,
        MealType.Other => Other,
        _ => Dinner
    };

    public static string ForExtra(string extraCategory) =>
        extraCategory == ExtraCategories.Snacks ? Snacks : Extras;

    public static string Display(string category) => category switch
    {
        Breakfast => "Frukost",
        Lunch => MealType.Lunch.ToSwedish(),
        PreDinnerSnacks => MealType.PreDinnerSnacks.ToSwedish(),
        Starter => MealType.Starter.ToSwedish(),
        Dessert => MealType.Dessert.ToSwedish(),
        Other => MealType.Other.ToSwedish(),
        Drinks => "Dryck",
        Snacks => ExtraCategories.Display(ExtraCategories.Snacks),
        Extras => ExtraCategories.Display(ExtraCategories.Other),
        _ => MealType.Dinner.ToSwedish()
    };
}

public static class ExtraCategories
{
    public const string Snacks = "fika";
    public const string Other = "ovrigt";

    public static string Display(string category) =>
        category == Snacks ? "Fika/Snacks" : "Övrigt";

    public static string Normalize(string? category) =>
        category == Snacks ? Snacks : Other;
}

public sealed class ShoppingListItem
{
    public string IngredientId { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> Tags { get; set; } = [];
    public List<AmountPerUnit> Amounts { get; set; } = [];
    public List<string> UsedInMeals { get; set; } = [];

    /// <summary>Comments on the drinks behind this row, without duplicates.</summary>
    public List<string> Comments { get; set; } = [];
    public List<ShoppingListSource> Sources { get; set; } = [];
    public bool Checked { get; set; }

    /// <summary>The car that buys this row, or empty when no car has been chosen.</summary>
    public string CarId { get; set; } = "";

    /// <summary>
    /// The "övrigt" entries behind this row. Only set when the row comes solely from
    /// övrigt; rows shared with meals are listed with the meals instead.
    /// </summary>
    public List<string> ExtraIds { get; set; } = [];

    public bool IsExtra => ExtraIds.Count > 0;

    /// <summary>Which extras section the row belongs to; see <see cref="ExtraCategories"/>.</summary>
    public string ExtraCategory { get; set; } = ExtraCategories.Other;

    /// <summary>The tag used when grouping the shopping list.</summary>
    public string PrimaryTag =>
        Tags.Count > 0 ? Tags[0] : IngredientTags.Uncategorized;
}
