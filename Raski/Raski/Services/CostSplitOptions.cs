namespace Raski.Services;

/// <summary>Where the trip costs (B-057) live: CostSplit's database in the same Firebase project, and its app.</summary>
public sealed class CostSplitOptions
{
    public const string SectionName = "CostSplit";

    /// <summary>CostSplit's own Firestore database (LifeHub D-010), never Raski's "(default)".</summary>
    public string DatabaseId { get; set; } = "costsplit";

    /// <summary>The CostSplit app for this environment, ending with a slash.</summary>
    public string AppUrl { get; set; } = "https://costsplit.krispinsson.se/";

    public string GroupUrl(string groupId) => $"{AppUrl.TrimEnd('/')}/grupper/{Uri.EscapeDataString(groupId)}";

    public string GroupSettingsUrl(string groupId) => $"{GroupUrl(groupId)}/installningar";
}
