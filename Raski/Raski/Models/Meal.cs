namespace Raski.Models;

public enum MealType
{
    Lunch,
    // Declared order is the order meals are listed within a day; Firestore stores names, not numbers.
    PreDinnerSnacks,
    Starter,
    Dinner,
    Dessert,
    Other
}

public static class MealTypeExtensions
{
    public static string ToFirestore(this MealType type) => type switch
    {
        MealType.Lunch => "lunch",
        MealType.PreDinnerSnacks => "preDinnerSnacks",
        MealType.Starter => "starter",
        MealType.Dessert => "dessert",
        MealType.Other => "other",
        _ => "dinner"
    };

    public static MealType ParseMealType(string? value) => value?.ToLowerInvariant() switch
    {
        "lunch" => MealType.Lunch,
        "predinnersnacks" => MealType.PreDinnerSnacks,
        "starter" => MealType.Starter,
        "dessert" => MealType.Dessert,
        "other" => MealType.Other,
        _ => MealType.Dinner
    };

    public static string ToSwedish(this MealType type) => type switch
    {
        MealType.Lunch => "Lunch",
        MealType.PreDinnerSnacks => "Försnacks",
        MealType.Starter => "Förrätt",
        MealType.Dessert => "Efterrätt",
        MealType.Other => "Annan",
        _ => "Middag"
    };
}

public sealed class Meal
{
    public string Id { get; set; } = "";
    public string TripId { get; set; } = "";
    public DateOnly Date { get; set; }
    public MealType Type { get; set; }
    public string Title { get; set; } = "";
    public List<MealResponsible> Responsibles { get; set; } = [];
    public string RecipeUrl { get; set; } = "";
    public string Comment { get; set; } = "";
    public List<MealIngredient> Ingredients { get; set; } = [];
    public List<MealDrink> Drinks { get; set; } = [];

    public bool HasResponsible => Responsibles.Count > 0;

    public IEnumerable<string> ResponsibleKeys => Responsibles.Select(r => r.Key).Where(k => k.Length > 0);

    /// <summary>Comma-separated names, shortened to the first two and "+N" when there are more.</summary>
    public string ResponsibleSummary
    {
        get
        {
            var names = Responsibles.Select(r => r.Name.Trim()).Where(n => n.Length > 0).ToList();
            return names.Count <= 2
                ? string.Join(", ", names)
                : $"{string.Join(", ", names.Take(2))} +{names.Count - 2}";
        }
    }

    public string ResponsibleNames => string.Join(", ", Responsibles.Select(r => r.Name.Trim()).Where(n => n.Length > 0));

    /// <summary>Like <see cref="ResponsibleSummary"/> but with short names, for one-line overviews.</summary>
    public string ResponsibleShortSummary
    {
        get
        {
            var names = Responsibles.Select(r => r.ShortName).Where(n => n.Length > 0).ToList();
            return names.Count <= 2
                ? string.Join(", ", names)
                : $"{string.Join(", ", names.Take(2))} +{names.Count - 2}";
        }
    }
}

/// <summary>
/// A member, a household (prefixed uid, see <see cref="ResponsibleOptions"/>) or a free-text name
/// responsible for a meal.
/// </summary>
public sealed record MealResponsible(string Uid, string Name)
{
    /// <summary>Uid for members and households, otherwise the free-text name so anonymous people can be filtered too.</summary>
    public string Key =>
        !string.IsNullOrEmpty(Uid) ? Uid
        : string.IsNullOrWhiteSpace(Name) ? ""
        : "name:" + Name.Trim().ToLowerInvariant();

    /// <summary>
    /// "Alexander S" for people; households keep their name without a leading "Hushåll", since
    /// "Anna och Erik" or "Krispinsson" is already short and shortening it would lose the meaning.
    /// </summary>
    public string ShortName
    {
        get
        {
            var name = Name.Trim();
            if (ResponsibleOptions.IsHousehold(Uid))
            {
                const string prefix = "Hushåll ";
                return name.StartsWith(prefix, StringComparison.CurrentCultureIgnoreCase) && name.Length > prefix.Length
                    ? name[prefix.Length..].Trim()
                    : name;
            }

            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length < 2 ? name : $"{parts[0]} {parts[^1][0]}";
        }
    }

    /// <summary>Reads the list, falling back to the single responsible stored before multiple were supported.</summary>
    public static List<MealResponsible> FromStored(IEnumerable<MealResponsible>? list, string? legacyUid, string? legacyName)
    {
        var stored = list?.Where(r => r.Key.Length > 0).ToList() ?? [];
        if (stored.Count > 0)
        {
            return stored;
        }

        var legacy = new MealResponsible(legacyUid ?? "", legacyName ?? "");
        return legacy.Key.Length > 0 ? [legacy] : [];
    }
}

public sealed class MealDrink
{
    public string IngredientId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Quantity { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Url { get; set; } = "";
    public string Comment { get; set; } = "";
}

public sealed class MealIngredient
{
    public string IngredientId { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Amount { get; set; }
    public string Unit { get; set; } = "";
}
