using System.Globalization;

namespace Raski.Models;

/// <summary>Something a participant did on a trip, e.g. added an item to the shopping list (B-098).</summary>
public sealed class ActivityEntry
{
    public string Id { get; set; } = "";
    public string TripId { get; set; } = "";
    public string TripName { get; set; } = "";
    public string Type { get; set; } = "";
    public string ActorUid { get; set; } = "";
    public string ActorName { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>The meal, poll, item etc. the entry is about, so entries about the same thing can be merged.</summary>
    public string TargetId { get; set; } = "";

    /// <summary>The target's name when the entry was written, so it can be shown after the target is removed.</summary>
    public string TargetName { get; set; } = "";

    /// <summary>Extra description of the target, e.g. the meal's type and day.</summary>
    public string Context { get; set; } = "";

    /// <summary>What changed, e.g. added ingredients or the chosen poll answers.</summary>
    public List<string> Items { get; set; } = [];
}

/// <summary>An entry to log, before actor, time and trip are filled in.</summary>
public sealed record ActivityDraft(
    string Type,
    string TargetId = "",
    string TargetName = "",
    string Context = "",
    IReadOnlyList<string>? Items = null);

public static class ActivityTypes
{
    public const string TripCreated = "trip.created";
    public const string TripUpdated = "trip.updated";
    public const string TripDeleted = "trip.deleted";
    public const string MemberAdded = "member.added";
    public const string MemberRemoved = "member.removed";

    public const string MealCreated = "meal.created";
    public const string MealUpdated = "meal.updated";
    public const string MealDeleted = "meal.deleted";
    public const string MealIngredientsAdded = "meal.ingredientsAdded";
    public const string MealIngredientsRemoved = "meal.ingredientsRemoved";
    public const string MealIngredientsChanged = "meal.ingredientsChanged";
    public const string MealDrinksAdded = "meal.drinksAdded";
    public const string MealDrinksRemoved = "meal.drinksRemoved";
    public const string MealDrinksChanged = "meal.drinksChanged";
    public const string MealResponsiblesChanged = "meal.responsiblesChanged";

    public const string BreakfastAdded = "breakfast.added";
    public const string BreakfastRemoved = "breakfast.removed";
    public const string BreakfastChanged = "breakfast.changed";

    public const string TripDrinksAdded = "drinks.added";
    public const string TripDrinksRemoved = "drinks.removed";
    public const string TripDrinksChanged = "drinks.changed";

    public const string SuggestionCreated = "suggestion.created";
    public const string SuggestionUpdated = "suggestion.updated";
    public const string SuggestionDeleted = "suggestion.deleted";

    public const string BringAdded = "bring.added";
    public const string BringUpdated = "bring.updated";
    public const string BringDeleted = "bring.deleted";
    public const string BringResponsibleChanged = "bring.responsibleChanged";
    public const string BringSectionCreated = "bringSection.created";
    public const string BringSectionRenamed = "bringSection.renamed";
    public const string BringSectionDeleted = "bringSection.deleted";

    public const string ShoppingAdded = "shopping.added";
    public const string ShoppingUpdated = "shopping.updated";
    public const string ShoppingDeleted = "shopping.deleted";
    public const string ShoppingChecked = "shopping.checked";
    public const string ShoppingUnchecked = "shopping.unchecked";

    public const string CarAdded = "car.added";
    public const string CarUpdated = "car.updated";
    public const string CarDeleted = "car.deleted";

    public const string PollCreated = "poll.created";
    public const string PollUpdated = "poll.updated";
    public const string PollClosed = "poll.closed";
    public const string PollReopened = "poll.reopened";
    public const string PollDeleted = "poll.deleted";
    public const string PollVoted = "poll.voted";
    public const string PollVoteRemoved = "poll.voteRemoved";
    public const string PollOtherVoteDeleted = "poll.otherVoteDeleted";
    public const string PollOptionAdded = "poll.optionAdded";
    public const string PollOptionRenamed = "poll.optionRenamed";
    public const string PollOptionRemoved = "poll.optionRemoved";

    public const string PolicyCreated = "policy.created";
    public const string PolicyUpdated = "policy.updated";
    public const string PolicyDeleted = "policy.deleted";
    public const string PolicyAccepted = "policy.accepted";
}

/// <summary>Entries of the same kind by the same person close together in time, shown as one row.</summary>
public sealed class ActivityGroup
{
    /// <summary>Entries closer together than this are merged.</summary>
    public static readonly TimeSpan MergeWindow = TimeSpan.FromMinutes(3);

    /// <summary>Newest first.</summary>
    public List<ActivityEntry> Entries { get; } = [];

    public ActivityEntry Latest => Entries[0];
    public DateTimeOffset CreatedAt => Latest.CreatedAt;

    /// <summary>Merges entries, which must be sorted newest first. Groups come out newest first.</summary>
    public static IReadOnlyList<ActivityGroup> Merge(IEnumerable<ActivityEntry> entries)
    {
        var groups = new List<ActivityGroup>();
        var open = new Dictionary<string, ActivityGroup>(StringComparer.Ordinal);

        foreach (var entry in entries)
        {
            var key = ActivityText.MergeKey(entry);

            // Chained, so a long burst of edits stays one row as long as no pause exceeds the window.
            if (open.TryGetValue(key, out var group) && group.Entries[^1].CreatedAt - entry.CreatedAt <= MergeWindow)
            {
                group.Entries.Add(entry);
                continue;
            }

            group = new ActivityGroup();
            group.Entries.Add(entry);
            groups.Add(group);
            open[key] = group;
        }

        return groups;
    }
}

/// <summary>Swedish texts for activity entries. Built when shown so the wording can change afterwards.</summary>
public static class ActivityText
{
    private enum Merge
    {
        /// <summary>Entries about different targets are listed together, e.g. several checked items.</summary>
        Targets,

        /// <summary>Entries about the same target collect their items, e.g. ingredients added to one meal.</summary>
        Items,

        /// <summary>Entries about the same target where the newest replaces the rest, e.g. a changed vote.</summary>
        Latest
    }

    private sealed record Definition(Merge Merge, Func<ActivityGroup, string> Describe);

    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    private static readonly Dictionary<string, Definition> Definitions = new(StringComparer.Ordinal)
    {
        [ActivityTypes.TripCreated] = new(Merge.Latest, g => $"skapade resan {Target(g)}"),
        [ActivityTypes.TripUpdated] = new(Merge.Items, g => $"ändrade {Join(Items(g))} för resan"),
        [ActivityTypes.TripDeleted] = new(Merge.Latest, g => $"tog bort resan {Target(g)}"),
        [ActivityTypes.MemberAdded] = new(Merge.Targets, g => $"la till {Join(Targets(g))} som {Plural(Targets(g), "deltagare", "deltagare")}"),
        [ActivityTypes.MemberRemoved] = new(Merge.Targets, g => $"tog bort {Join(Targets(g))} från resan"),

        [ActivityTypes.MealCreated] = new(Merge.Targets, g => $"la till {Plural(Targets(g), "måltiden", "måltiderna")} {TargetsWithContext(g)}"),
        [ActivityTypes.MealUpdated] = new(Merge.Items, g => $"ändrade {Join(Items(g))} på {TargetWithContext(g)}"),
        [ActivityTypes.MealDeleted] = new(Merge.Targets, g => $"tog bort {Plural(Targets(g), "måltiden", "måltiderna")} {TargetsWithContext(g)}"),
        [ActivityTypes.MealIngredientsAdded] = new(Merge.Items, g => $"la till {Join(Items(g))} på {TargetWithContext(g)}"),
        [ActivityTypes.MealIngredientsRemoved] = new(Merge.Items, g => $"tog bort {Join(Items(g))} från {TargetWithContext(g)}"),
        [ActivityTypes.MealIngredientsChanged] = new(Merge.Items, g => $"ändrade mängden för {Join(Items(g))} på {TargetWithContext(g)}"),
        [ActivityTypes.MealDrinksAdded] = new(Merge.Items, g => $"la till {Plural(Items(g), "drycken", "dryckerna")} {Join(Items(g))} på {TargetWithContext(g)}"),
        [ActivityTypes.MealDrinksRemoved] = new(Merge.Items, g => $"tog bort {Plural(Items(g), "drycken", "dryckerna")} {Join(Items(g))} från {TargetWithContext(g)}"),
        [ActivityTypes.MealDrinksChanged] = new(Merge.Items, g => $"ändrade {Plural(Items(g), "drycken", "dryckerna")} {Join(Items(g))} på {TargetWithContext(g)}"),
        [ActivityTypes.MealResponsiblesChanged] = new(Merge.Latest, g => Items(g).Count == 0
            ? $"tog bort ansvarig för {TargetWithContext(g)}"
            : $"satte {Join(Items(g))} som {Plural(Items(g), "ansvarig", "ansvariga")} för {TargetWithContext(g)}"),

        [ActivityTypes.BreakfastAdded] = new(Merge.Items, g => $"la till {Join(Items(g))} i frukosten"),
        [ActivityTypes.BreakfastRemoved] = new(Merge.Items, g => $"tog bort {Join(Items(g))} från frukosten"),
        [ActivityTypes.BreakfastChanged] = new(Merge.Items, g => $"ändrade mängden för {Join(Items(g))} i frukosten"),

        [ActivityTypes.TripDrinksAdded] = new(Merge.Items, g => $"la till {Join(Items(g))} i dryck för resan"),
        [ActivityTypes.TripDrinksRemoved] = new(Merge.Items, g => $"tog bort {Join(Items(g))} från dryck för resan"),
        [ActivityTypes.TripDrinksChanged] = new(Merge.Items, g => $"ändrade {Join(Items(g))} i dryck för resan"),

        [ActivityTypes.SuggestionCreated] = new(Merge.Targets, g => $"föreslog {Join(Targets(g))}"),
        [ActivityTypes.SuggestionUpdated] = new(Merge.Targets, g => $"ändrade {Plural(Targets(g), "förslaget", "förslagen")} {Join(Targets(g))}"),
        [ActivityTypes.SuggestionDeleted] = new(Merge.Targets, g => $"tog bort {Plural(Targets(g), "förslaget", "förslagen")} {Join(Targets(g))}"),

        [ActivityTypes.BringAdded] = new(Merge.Targets, g => $"la till {Join(Targets(g))} i {SectionContext(g)}"),
        [ActivityTypes.BringUpdated] = new(Merge.Targets, g => $"ändrade {Join(Targets(g))} i {SectionContext(g)}"),
        [ActivityTypes.BringDeleted] = new(Merge.Targets, g => $"tog bort {Join(Targets(g))} från {SectionContext(g)}"),
        [ActivityTypes.BringResponsibleChanged] = new(Merge.Latest, g => Items(g).Count == 0
            ? $"tog bort ansvarig för {Target(g)} i {SectionContext(g)}"
            : $"satte {Join(Items(g))} som ansvarig för {Target(g)} i {SectionContext(g)}"),
        [ActivityTypes.BringSectionCreated] = new(Merge.Targets, g => $"la till {Plural(Targets(g), "sektionen", "sektionerna")} {Join(Targets(g))}"),
        [ActivityTypes.BringSectionRenamed] = new(Merge.Latest, g => $"döpte om sektionen {Join(Items(g))} till {Target(g)}"),
        [ActivityTypes.BringSectionDeleted] = new(Merge.Targets, g => $"tog bort {Plural(Targets(g), "sektionen", "sektionerna")} {Join(Targets(g))}"),

        [ActivityTypes.ShoppingAdded] = new(Merge.Targets, g => $"la till {Join(Targets(g))} på inköpslistan"),
        [ActivityTypes.ShoppingUpdated] = new(Merge.Targets, g => $"ändrade {Join(Targets(g))} på inköpslistan"),
        [ActivityTypes.ShoppingDeleted] = new(Merge.Targets, g => $"tog bort {Join(Targets(g))} från inköpslistan"),
        [ActivityTypes.ShoppingChecked] = new(Merge.Targets, g => $"bockade av {Join(Targets(g))} på inköpslistan"),
        [ActivityTypes.ShoppingUnchecked] = new(Merge.Targets, g => $"tog bort bocken för {Join(Targets(g))} på inköpslistan"),

        [ActivityTypes.CarAdded] = new(Merge.Targets, g => $"la till {Plural(Targets(g), "bilen", "bilarna")} {Join(Targets(g))}"),
        [ActivityTypes.CarUpdated] = new(Merge.Targets, g => $"ändrade {Plural(Targets(g), "bilen", "bilarna")} {Join(Targets(g))}"),
        [ActivityTypes.CarDeleted] = new(Merge.Targets, g => $"tog bort {Plural(Targets(g), "bilen", "bilarna")} {Join(Targets(g))}"),

        [ActivityTypes.PollCreated] = new(Merge.Targets, g => $"skapade {Plural(Targets(g), "omröstningen", "omröstningarna")} {Join(Targets(g).Select(Quote))}"),
        [ActivityTypes.PollUpdated] = new(Merge.Latest, g => $"ändrade omröstningen {Quote(Target(g))}"),
        [ActivityTypes.PollClosed] = new(Merge.Latest, g => $"stängde omröstningen {Quote(Target(g))}"),
        [ActivityTypes.PollReopened] = new(Merge.Latest, g => $"öppnade omröstningen {Quote(Target(g))} igen"),
        [ActivityTypes.PollDeleted] = new(Merge.Targets, g => $"tog bort {Plural(Targets(g), "omröstningen", "omröstningarna")} {Join(Targets(g).Select(Quote))}"),
        [ActivityTypes.PollVoted] = new(Merge.Latest, g => $"röstade {Join(Items(g))} på omröstningen {Quote(Target(g))}"),
        [ActivityTypes.PollVoteRemoved] = new(Merge.Latest, g => $"tog bort sin röst på omröstningen {Quote(Target(g))}"),
        [ActivityTypes.PollOtherVoteDeleted] = new(Merge.Items, g => $"tog bort rösten från {Join(Items(g))} på omröstningen {Quote(Target(g))}"),
        [ActivityTypes.PollOptionAdded] = new(Merge.Items, g => $"la till {Plural(Items(g), "alternativet", "alternativen")} {Join(Items(g))} i omröstningen {Quote(Target(g))}"),
        [ActivityTypes.PollOptionRenamed] = new(Merge.Items, g => $"ändrade {Plural(Items(g), "alternativet", "alternativen")} {Join(Items(g))} i omröstningen {Quote(Target(g))}"),
        [ActivityTypes.PollOptionRemoved] = new(Merge.Items, g => $"tog bort {Plural(Items(g), "alternativet", "alternativen")} {Join(Items(g))} från omröstningen {Quote(Target(g))}"),

        [ActivityTypes.PolicyCreated] = new(Merge.Targets, g => $"la till {Plural(Targets(g), "policyn", "policyerna")} {Join(Targets(g))}"),
        [ActivityTypes.PolicyUpdated] = new(Merge.Targets, g => $"ändrade {Plural(Targets(g), "policyn", "policyerna")} {Join(Targets(g))}"),
        [ActivityTypes.PolicyDeleted] = new(Merge.Targets, g => $"tog bort {Plural(Targets(g), "policyn", "policyerna")} {Join(Targets(g))}"),
        [ActivityTypes.PolicyAccepted] = new(Merge.Targets, g => $"bekräftade {Plural(Targets(g), "policyn", "policyerna")} {Join(Targets(g))}")
    };

    /// <summary>What the actor did, without the actor's name, e.g. "la till Makaroner på inköpslistan".</summary>
    public static string Describe(ActivityGroup group) =>
        Definitions.TryGetValue(group.Latest.Type, out var definition)
            ? definition.Describe(group)
            : $"gjorde en ändring ({group.Latest.Type})";

    /// <summary>Entries with the same key may be merged into one row.</summary>
    public static string MergeKey(ActivityEntry entry)
    {
        var merge = Definitions.TryGetValue(entry.Type, out var definition) ? definition.Merge : Merge.Latest;
        var target = merge == Merge.Targets ? "" : entry.TargetId;
        return string.Join('\u001f', entry.TripId, entry.ActorUid, entry.Type, target);
    }

    /// <summary>"A", "A och B", "A, B och C".</summary>
    public static string Join(IEnumerable<string> parts)
    {
        var list = parts.Where(p => p.Length > 0).ToList();

        return list.Count switch
        {
            0 => "",
            1 => list[0],
            _ => $"{string.Join(", ", list.Take(list.Count - 1))} och {list[^1]}"
        };
    }

    /// <summary>The meal's type and day, e.g. "middag tis 24/12".</summary>
    public static string MealContext(MealType type, DateOnly date)
    {
        var day = date.ToString("ddd d/M", Swedish);
        return type == MealType.Other ? day : $"{type.ToSwedish().ToLower(Swedish)} {day}";
    }

    /// <summary>Oldest first, so a list reads in the order things were done.</summary>
    private static IEnumerable<ActivityEntry> Chronological(ActivityGroup group) =>
        Enumerable.Reverse(group.Entries);

    private static List<string> Targets(ActivityGroup group) =>
        [.. Chronological(group).Select(e => e.TargetName).Where(n => n.Length > 0).Distinct(StringComparer.CurrentCultureIgnoreCase)];

    private static List<string> Items(ActivityGroup group)
    {
        var merge = Definitions.TryGetValue(group.Latest.Type, out var definition) ? definition.Merge : Merge.Latest;

        return merge == Merge.Latest
            ? group.Latest.Items
            : [.. Chronological(group).SelectMany(e => e.Items).Distinct(StringComparer.CurrentCultureIgnoreCase)];
    }

    private static string Target(ActivityGroup group) =>
        group.Latest.TargetName.Length > 0 ? group.Latest.TargetName : "(namnlös)";

    private static string TargetWithContext(ActivityGroup group) =>
        WithContext(Target(group), group.Latest.Context);

    // Each target keeps its own context, e.g. two meals on different days.
    private static string TargetsWithContext(ActivityGroup group) =>
        Join(Chronological(group)
            .DistinctBy(e => e.TargetId)
            .Select(e => WithContext(e.TargetName.Length > 0 ? e.TargetName : "(namnlös)", e.Context)));

    private static string SectionContext(ActivityGroup group) =>
        group.Latest.Context.Length > 0 ? group.Latest.Context : "Vem tar med";

    private static string WithContext(string name, string context) =>
        context.Length > 0 ? $"{name} ({context})" : name;

    private static string Plural(IReadOnlyCollection<string> list, string one, string many) =>
        list.Count > 1 ? many : one;

    private static string Quote(string text) => $"”{text}”";
}
