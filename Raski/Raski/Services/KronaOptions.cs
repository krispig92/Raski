namespace Raski.Services;

/// <summary>Where the trip costs (B-057) live: Krona's database in the same Firebase project, and its app.</summary>
public sealed class KronaOptions
{
    public const string SectionName = "Krona";

    /// <summary>Krona's own Firestore database (LifeHub D-010), never Raski's "(default)".</summary>
    public string DatabaseId { get; set; } = "costsplit";

    /// <summary>The Krona app for this environment, ending with a slash.</summary>
    public string AppUrl { get; set; } = "https://krona.web.app/";

    public string GroupUrl(string groupId) => $"{AppUrl.TrimEnd('/')}/grupper/{Uri.EscapeDataString(groupId)}";

    public string GroupSettingsUrl(string groupId) => $"{GroupUrl(groupId)}/installningar";
}
