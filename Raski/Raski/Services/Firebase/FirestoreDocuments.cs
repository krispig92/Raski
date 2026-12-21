using System.Globalization;
using System.Text.Json.Serialization;
using Raski.Models;

namespace Raski.Services.Firebase;

/// <summary>
/// Firestore document shapes. Kept separate from the domain models because
/// Firestore has no DateOnly/decimal/enum support: dates are stored as ISO
/// strings (sortable), amounts as doubles and enums as lowercase strings.
/// </summary>
internal static class FirestoreFormat
{
    public const string DateFormat = "yyyy-MM-dd";

    public static string ToIso(DateOnly date) =>
        date.ToString(DateFormat, CultureInfo.InvariantCulture);

    public static DateOnly ParseDate(string? value) =>
        DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : default;

    public static string UtcNow() =>
        DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
}

internal sealed class UserDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("displayName")] public string? DisplayName { get; set; }
    [JsonPropertyName("email")] public string? Email { get; set; }
    [JsonPropertyName("photoUrl")] public string? PhotoUrl { get; set; }
    [JsonPropertyName("theme")] public string? Theme { get; set; }
    [JsonPropertyName("isGlobalAdmin")] public bool IsGlobalAdmin { get; set; }
    [JsonPropertyName("allergies")] public List<string>? Allergies { get; set; }
    [JsonPropertyName("phone")] public string? Phone { get; set; }
    [JsonPropertyName("alcohol")] public string? Alcohol { get; set; }

    // Missing on users created before onboarding existed; they count as onboarded.
    [JsonPropertyName("onboardingCompleted")] public bool? OnboardingCompleted { get; set; }

    // Missing on users onboarded before versioning; they completed version 1.
    [JsonPropertyName("onboardingVersion")] public int? OnboardingVersion { get; set; }
    [JsonPropertyName("lastSeenVersion")] public string? LastSeenVersion { get; set; }
    [JsonPropertyName("createdAt")] public string? CreatedAt { get; set; }
    [JsonPropertyName("lastLoginAt")] public string? LastLoginAt { get; set; }

    public UserProfile ToModel() => new()
    {
        Uid = Id,
        DisplayName = DisplayName ?? "",
        Email = Email ?? "",
        PhotoUrl = PhotoUrl ?? "",
        Phone = Phone ?? "",
        Theme = ThemeOptions.IsValid(Theme) ? Theme! : ThemeOptions.System,
        IsGlobalAdmin = IsGlobalAdmin,
        Allergies = AllergyNames.Distinct(Allergies),
        Alcohol = AlcoholPreferenceExtensions.ParseAlcoholPreference(Alcohol),
        OnboardingCompleted = OnboardingCompleted ?? true,
        OnboardingVersion = OnboardingVersion ?? 1,
        LastSeenVersion = LastSeenVersion,
        CreatedAt = DateTimeOffset.TryParse(CreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at)
            ? at
            : null,
        LastLoginAt = DateTimeOffset.TryParse(LastLoginAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var login)
            ? login
            : null
    };
}

internal sealed class HouseholdDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("memberUids")] public List<string>? MemberUids { get; set; }
    [JsonPropertyName("children")] public List<ChildDocument>? Children { get; set; }

    public Household ToModel() => new()
    {
        Id = Id,
        Name = Name ?? "",
        MemberUids = MemberUids ?? [],
        Children = [.. (Children ?? []).Select(c => c.ToModel())]
    };
}

internal sealed class ChildDocument
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("birthDate")] public string? BirthDate { get; set; }
    [JsonPropertyName("allergies")] public List<string>? Allergies { get; set; }

    public Child ToModel() => new()
    {
        Id = Id ?? "",
        Name = Name ?? "",
        BirthDate = FirestoreFormat.ParseDate(BirthDate),
        Allergies = AllergyNames.Distinct(Allergies)
    };

    public static object From(Child child) => new
    {
        id = child.Id,
        name = child.Name,
        birthDate = FirestoreFormat.ToIso(child.BirthDate),
        allergies = child.Allergies
    };
}

internal sealed class FeatureRequestDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("description")] public string? Description { get; set; }
    [JsonPropertyName("createdByUid")] public string? CreatedByUid { get; set; }
    [JsonPropertyName("createdByName")] public string? CreatedByName { get; set; }
    [JsonPropertyName("createdByEmail")] public string? CreatedByEmail { get; set; }
    [JsonPropertyName("createdAt")] public string? CreatedAt { get; set; }
    [JsonPropertyName("registeredByUid")] public string? RegisteredByUid { get; set; }

    public FeatureRequest ToModel() => new()
    {
        Id = Id,
        Title = Title ?? "",
        Description = Description ?? "",
        CreatedByUid = CreatedByUid ?? "",
        CreatedByName = CreatedByName ?? "",
        CreatedByEmail = CreatedByEmail ?? "",
        RegisteredByUid = RegisteredByUid ?? "",
        CreatedAt = DateTimeOffset.TryParse(CreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at)
            ? at
            : null
    };
}

internal sealed class ErrorReportDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("fingerprint")] public string? Fingerprint { get; set; }
    [JsonPropertyName("source")] public string? Source { get; set; }
    [JsonPropertyName("category")] public string? Category { get; set; }
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("message")] public string? Message { get; set; }
    [JsonPropertyName("stack")] public string? Stack { get; set; }
    [JsonPropertyName("context")] public string? Context { get; set; }
    [JsonPropertyName("route")] public string? Route { get; set; }
    [JsonPropertyName("version")] public string? Version { get; set; }
    [JsonPropertyName("userAgent")] public string? UserAgent { get; set; }
    [JsonPropertyName("uid")] public string? Uid { get; set; }
    [JsonPropertyName("createdAt")] public string? CreatedAt { get; set; }

    public static string ToFirestore(ErrorSource source) => source switch
    {
        ErrorSource.Caught => "caught",
        ErrorSource.JavaScript => "js",
        _ => "unhandled"
    };

    public static string ToFirestore(ErrorCategory category) => category switch
    {
        ErrorCategory.Network => "network",
        _ => "app"
    };

    public ErrorReport ToModel() => new()
    {
        Id = Id,
        Fingerprint = Fingerprint ?? "",
        Source = Source switch
        {
            "caught" => ErrorSource.Caught,
            "js" => ErrorSource.JavaScript,
            _ => ErrorSource.Unhandled
        },
        Category = Category == "network" ? ErrorCategory.Network : ErrorCategory.App,
        Type = Type ?? "",
        Message = Message ?? "",
        Stack = Stack ?? "",
        Context = Context ?? "",
        Route = Route ?? "",
        Version = Version ?? "",
        UserAgent = UserAgent ?? "",
        Uid = Uid ?? "",
        CreatedAt = DateTimeOffset.TryParse(CreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at)
            ? at
            : null
    };
}

internal sealed class ErrorGroupDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("resolvedAt")] public string? ResolvedAt { get; set; }
    [JsonPropertyName("resolvedVersion")] public string? ResolvedVersion { get; set; }

    public ErrorResolution? ToResolution() =>
        DateTimeOffset.TryParse(ResolvedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at)
            ? new ErrorResolution(at, ResolvedVersion ?? "")
            : null;
}

internal sealed class TripDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("destination")] public string? Destination { get; set; }
    [JsonPropertyName("destinationUrl")] public string? DestinationUrl { get; set; }
    [JsonPropertyName("accommodationUrl")] public string? AccommodationUrl { get; set; }
    [JsonPropertyName("accommodationPhone")] public string? AccommodationPhone { get; set; }
    [JsonPropertyName("startDate")] public string? StartDate { get; set; }
    [JsonPropertyName("endDate")] public string? EndDate { get; set; }
    [JsonPropertyName("notes")] public string? Notes { get; set; }
    [JsonPropertyName("ownerUid")] public string? OwnerUid { get; set; }
    [JsonPropertyName("memberUids")] public List<string>? MemberUids { get; set; }
    [JsonPropertyName("pendingEmails")] public List<string>? PendingEmails { get; set; }
    [JsonPropertyName("breakfastOnFirstDay")] public bool? BreakfastOnFirstDay { get; set; }
    [JsonPropertyName("breakfastOnLastDay")] public bool? BreakfastOnLastDay { get; set; }
    [JsonPropertyName("deletedAt")] public string? DeletedAt { get; set; }
    [JsonPropertyName("costSplitGroupId")] public string? CostSplitGroupId { get; set; }
    [JsonPropertyName("costSplitIncludesChildren")] public bool? CostSplitIncludesChildren { get; set; }

    public Trip ToModel() => new()
    {
        Id = Id,
        Name = Name ?? "",
        Destination = Destination ?? "",
        DestinationUrl = string.IsNullOrWhiteSpace(DestinationUrl) ? null : DestinationUrl,
        AccommodationUrl = string.IsNullOrWhiteSpace(AccommodationUrl) ? null : AccommodationUrl,
        AccommodationPhone = string.IsNullOrWhiteSpace(AccommodationPhone) ? null : AccommodationPhone,
        StartDate = FirestoreFormat.ParseDate(StartDate),
        EndDate = FirestoreFormat.ParseDate(EndDate),
        Notes = Notes,
        OwnerUid = OwnerUid ?? "",
        MemberUids = MemberUids ?? [],
        // Trips created before these settings existed get the defaults.
        BreakfastOnFirstDay = BreakfastOnFirstDay ?? false,
        BreakfastOnLastDay = BreakfastOnLastDay ?? true,
        CostSplitGroupId = string.IsNullOrWhiteSpace(CostSplitGroupId) ? null : CostSplitGroupId,
        CostSplitIncludesChildren = CostSplitIncludesChildren ?? false,
        DeletedAt = DateTimeOffset.TryParse(DeletedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var deletedAt)
            ? deletedAt
            : null
    };
}

internal sealed class TripMemberDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("displayName")] public string? DisplayName { get; set; }
    [JsonPropertyName("email")] public string? Email { get; set; }
    [JsonPropertyName("photoUrl")] public string? PhotoUrl { get; set; }
    [JsonPropertyName("role")] public string? Role { get; set; }
    [JsonPropertyName("alcohol")] public string? Alcohol { get; set; }
    [JsonPropertyName("canManagePolicies")] public bool? CanManagePolicies { get; set; }

    public TripMember ToModel() => new()
    {
        Uid = Id,
        DisplayName = DisplayName ?? "",
        Email = Email ?? "",
        PhotoUrl = PhotoUrl ?? "",
        Role = Role == MemberRoles.Admin ? MemberRoles.Admin : MemberRoles.Member,
        Alcohol = AlcoholPreferenceExtensions.ParseAlcoholPreference(Alcohol),
        CanManagePolicies = CanManagePolicies == true
    };
}

internal sealed class MealDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("date")] public string? Date { get; set; }
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("responsibleUid")] public string? ResponsibleUid { get; set; }
    [JsonPropertyName("responsibleName")] public string? ResponsibleName { get; set; }
    [JsonPropertyName("responsibles")] public List<MealResponsiblePayload>? Responsibles { get; set; }
    [JsonPropertyName("recipeUrl")] public string? RecipeUrl { get; set; }
    [JsonPropertyName("comment")] public string? Comment { get; set; }
    [JsonPropertyName("ingredients")] public List<MealIngredientDocument>? Ingredients { get; set; }
    [JsonPropertyName("drinks")] public List<MealDrinkPayload>? Drinks { get; set; }

    public Meal ToModel(string tripId) => new()
    {
        Id = Id,
        TripId = tripId,
        Date = FirestoreFormat.ParseDate(Date),
        Type = MealTypeExtensions.ParseMealType(Type),
        Title = Title ?? "",
        Responsibles = MealResponsible.FromStored(Responsibles?.Select(r => r.ToModel()), ResponsibleUid, ResponsibleName),
        RecipeUrl = RecipeUrl ?? "",
        Comment = Comment ?? "",
        Ingredients = Ingredients?.Select(i => i.ToModel()).ToList() ?? [],
        Drinks = Drinks?.Select(d => d.ToModel()).ToList() ?? []
    };
}

internal sealed class MealIngredientDocument
{
    [JsonPropertyName("ingredientId")] public string? IngredientId { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("amount")] public double Amount { get; set; }
    [JsonPropertyName("unit")] public string? Unit { get; set; }

    public MealIngredient ToModel() => new()
    {
        IngredientId = IngredientId ?? "",
        Name = Name ?? "",
        Amount = (decimal)Amount,
        Unit = UnitDefinition.Normalize(Unit)
    };
}

internal sealed class BreakfastDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("ingredients")] public List<BreakfastIngredientDocument>? Ingredients { get; set; }

    public Breakfast ToModel(string tripId) => new()
    {
        TripId = tripId,
        Ingredients = Ingredients?.Select(i => i.ToModel()).ToList() ?? []
    };
}

internal sealed class TripDrinksDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("drinks")] public List<MealDrinkPayload>? Drinks { get; set; }
}

internal sealed class BreakfastIngredientDocument
{
    [JsonPropertyName("ingredientId")] public string? IngredientId { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("amount")] public double Amount { get; set; }
    [JsonPropertyName("unit")] public string? Unit { get; set; }
    [JsonPropertyName("scope")] public string? Scope { get; set; }

    public BreakfastIngredient ToModel() => new()
    {
        IngredientId = IngredientId ?? "",
        Name = Name ?? "",
        Amount = (decimal)Amount,
        Unit = UnitDefinition.Normalize(Unit),
        Scope = BreakfastAmountScopeExtensions.ParseBreakfastAmountScope(Scope)
    };
}

internal sealed class BringItemDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("quantity")] public int Quantity { get; set; }
    [JsonPropertyName("responsibleUid")] public string? ResponsibleUid { get; set; }
    [JsonPropertyName("responsibleName")] public string? ResponsibleName { get; set; }
    [JsonPropertyName("sectionId")] public string? SectionId { get; set; }

    public BringItem ToModel(string tripId) => new()
    {
        Id = Id,
        TripId = tripId,
        SectionId = SectionId ?? "",
        Name = Name ?? "",
        Quantity = Quantity < 1 ? 1 : Quantity,
        ResponsibleUid = ResponsibleUid ?? "",
        ResponsibleName = ResponsibleName ?? ""
    };
}

internal sealed class MealSuggestionDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("recipeUrl")] public string? RecipeUrl { get; set; }
    [JsonPropertyName("comment")] public string? Comment { get; set; }

    public MealSuggestion ToModel(string tripId) => new()
    {
        Id = Id,
        TripId = tripId,
        Title = Title ?? "",
        RecipeUrl = RecipeUrl ?? "",
        Comment = Comment ?? ""
    };
}

internal sealed class BringSectionDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("order")] public int Order { get; set; }

    public BringSection ToModel(string tripId) => new()
    {
        Id = Id,
        TripId = tripId,
        Name = Name ?? "",
        Order = Order
    };
}

internal sealed class PollDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("question")] public string? Question { get; set; }
    [JsonPropertyName("allowMultiple")] public bool AllowMultiple { get; set; }
    [JsonPropertyName("maxChoices")] public int? MaxChoices { get; set; }
    [JsonPropertyName("allowCustomOptions")] public bool AllowCustomOptions { get; set; }
    [JsonPropertyName("oneVotePerHousehold")] public bool OneVotePerHousehold { get; set; }
    [JsonPropertyName("deadline")] public string? Deadline { get; set; }
    [JsonPropertyName("closed")] public bool Closed { get; set; }
    [JsonPropertyName("createdByUid")] public string? CreatedByUid { get; set; }
    [JsonPropertyName("createdByName")] public string? CreatedByName { get; set; }
    [JsonPropertyName("createdAt")] public string? CreatedAt { get; set; }

    public Poll ToModel(string tripId) => new()
    {
        Id = Id,
        TripId = tripId,
        Question = Question ?? "",
        AllowMultiple = AllowMultiple,
        MaxChoices = Math.Max(0, MaxChoices ?? 0),
        AllowCustomOptions = AllowCustomOptions,
        OneVotePerHousehold = OneVotePerHousehold,
        Deadline = DateTimeOffset.TryParse(Deadline, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var deadline)
            ? deadline
            : null,
        IsClosed = Closed,
        CreatedByUid = CreatedByUid ?? "",
        CreatedByName = CreatedByName ?? "",
        CreatedAt = CreatedAt ?? ""
    };
}

internal sealed class TripPolicyDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("text")] public string? Text { get; set; }
    [JsonPropertyName("createdAt")] public string? CreatedAt { get; set; }
    [JsonPropertyName("updatedAt")] public string? UpdatedAt { get; set; }
    [JsonPropertyName("acceptedBy")] public Dictionary<string, string>? AcceptedBy { get; set; }

    public TripPolicy ToModel(string tripId) => new()
    {
        Id = Id,
        TripId = tripId,
        Title = Title ?? "",
        Text = Text ?? "",
        CreatedAt = CreatedAt ?? "",
        UpdatedAt = UpdatedAt ?? "",
        AcceptedBy = AcceptedBy ?? []
    };
}

internal sealed class PollOptionDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("text")] public string? Text { get; set; }
    [JsonPropertyName("order")] public int Order { get; set; }
    [JsonPropertyName("addedByUid")] public string? AddedByUid { get; set; }
    [JsonPropertyName("addedByName")] public string? AddedByName { get; set; }

    public PollOption ToModel() => new()
    {
        Id = Id,
        Text = Text ?? "",
        Order = Order,
        AddedByUid = AddedByUid ?? "",
        AddedByName = AddedByName ?? ""
    };
}

internal sealed class PollVoteDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("voterName")] public string? VoterName { get; set; }
    [JsonPropertyName("householdId")] public string? HouseholdId { get; set; }
    [JsonPropertyName("optionIds")] public List<string>? OptionIds { get; set; }

    public PollVote ToModel() => new()
    {
        VoterUid = Id,
        VoterName = VoterName ?? "",
        HouseholdId = HouseholdId ?? "",
        OptionIds = OptionIds ?? []
    };
}

internal sealed class IngredientDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("nameLower")] public string? NameLower { get; set; }
    [JsonPropertyName("tags")] public List<string>? Tags { get; set; }
    [JsonPropertyName("defaultUnit")] public string? DefaultUnit { get; set; }
    [JsonPropertyName("mergedIntoId")] public string? MergedIntoId { get; set; }

    public Ingredient ToModel() => new()
    {
        Id = Id,
        Name = Name ?? "",
        NameLower = NameLower ?? (Name ?? "").ToLowerInvariant(),
        Tags = Tags ?? [],
        DefaultUnit = string.IsNullOrWhiteSpace(DefaultUnit) ? DefaultUnit : UnitDefinition.Normalize(DefaultUnit),
        MergedIntoId = MergedIntoId
    };
}

internal sealed class UnitDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("nameLower")] public string? NameLower { get; set; }
    [JsonPropertyName("plural")] public string? Plural { get; set; }
}

internal sealed class TagDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("nameLower")] public string? NameLower { get; set; }
}

internal sealed class AllergyDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("nameLower")] public string? NameLower { get; set; }
}

internal sealed class ShoppingStateDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("checked")] public bool Checked { get; set; }
    [JsonPropertyName("checkedByUid")] public string? CheckedByUid { get; set; }
    [JsonPropertyName("checkedAt")] public string? CheckedAt { get; set; }
    [JsonPropertyName("carId")] public string? CarId { get; set; }
}

internal sealed class CarDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("memberUids")] public List<string>? MemberUids { get; set; }
}

internal sealed class ShoppingExtraDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("ingredientId")] public string? IngredientId { get; set; }
    [JsonPropertyName("category")] public string? Category { get; set; }
    [JsonPropertyName("amount")] public decimal? Amount { get; set; }
    [JsonPropertyName("unit")] public string? Unit { get; set; }
}

internal sealed class InviteDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("tripId")] public string? TripId { get; set; }
    [JsonPropertyName("tripName")] public string? TripName { get; set; }
    [JsonPropertyName("email")] public string? Email { get; set; }
    [JsonPropertyName("invitedByUid")] public string? InvitedByUid { get; set; }
}

internal sealed class ActivityDocument
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("tripId")] public string? TripId { get; set; }
    [JsonPropertyName("tripName")] public string? TripName { get; set; }
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("actorUid")] public string? ActorUid { get; set; }
    [JsonPropertyName("actorName")] public string? ActorName { get; set; }
    [JsonPropertyName("createdAt")] public string? CreatedAt { get; set; }
    [JsonPropertyName("targetId")] public string? TargetId { get; set; }
    [JsonPropertyName("targetName")] public string? TargetName { get; set; }
    [JsonPropertyName("context")] public string? Context { get; set; }
    [JsonPropertyName("items")] public List<string>? Items { get; set; }

    public ActivityEntry ToModel() => new()
    {
        Id = Id,
        TripId = TripId ?? "",
        TripName = TripName ?? "",
        Type = Type ?? "",
        ActorUid = ActorUid ?? "",
        ActorName = ActorName ?? "",
        CreatedAt = DateTimeOffset.TryParse(CreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at)
            ? at
            : default,
        TargetId = TargetId ?? "",
        TargetName = TargetName ?? "",
        Context = Context ?? "",
        Items = Items ?? []
    };
}
