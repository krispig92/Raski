namespace Raski.Models;

public sealed class Trip
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Destination { get; set; } = "";
    public string? DestinationUrl { get; set; }
    public string? AccommodationUrl { get; set; }
    public string? AccommodationPhone { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Notes { get; set; }
    public string OwnerUid { get; set; } = "";
    public List<string> MemberUids { get; set; } = [];

    /// <summary>People usually arrive during the first day, so breakfast there is opt-in.</summary>
    public bool BreakfastOnFirstDay { get; set; }

    public bool BreakfastOnLastDay { get; set; } = true;

    /// <summary>The CostSplit group that holds the trip's costs (B-057), or null when none is linked.</summary>
    public string? CostSplitGroupId { get; set; }

    /// <summary>Whether the attending children are kept in the CostSplit group along with the participants.</summary>
    public bool CostSplitIncludesChildren { get; set; }

    /// <summary>Set when the trip is soft deleted; such trips are hidden everywhere.</summary>
    public DateTimeOffset? DeletedAt { get; set; }

    public bool IsDeleted => DeletedAt is not null;

    /// <summary>Every day of the trip, inclusive. Empty when the range is invalid.</summary>
    public IEnumerable<DateOnly> Days()
    {
        for (var day = StartDate; day <= EndDate; day = day.AddDays(1))
        {
            yield return day;
        }
    }

    /// <summary>Number of days the shared breakfast is eaten at the destination.</summary>
    public int BreakfastDays()
    {
        var days = EndDate.DayNumber - StartDate.DayNumber + 1;

        if (days <= 0)
        {
            return 0;
        }

        // On a one-day trip the first and last day are the same day.
        if (days == 1)
        {
            return BreakfastOnFirstDay || BreakfastOnLastDay ? 1 : 0;
        }

        return days - (BreakfastOnFirstDay ? 0 : 1) - (BreakfastOnLastDay ? 0 : 1);
    }

    public bool IsOwner(string? uid) =>
        !string.IsNullOrEmpty(uid) && OwnerUid == uid;
}

public sealed class TripMember
{
    public string Uid { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhotoUrl { get; set; } = "";
    public string Role { get; set; } = MemberRoles.Member;

    /// <summary>Copied from the profile when joining so later profile changes keep trip history intact.</summary>
    public AlcoholPreference? Alcohol { get; set; }

    public bool IsAdmin => Role == MemberRoles.Admin;

    /// <summary>Granted by the trip owner or a global admin; allows creating, editing and deleting policies.</summary>
    public bool CanManagePolicies { get; set; }

    /// <summary>True for a participant added by email who has not signed in yet.</summary>
    public bool IsPending => IsPendingId(Uid);

    public const string PendingPrefix = "pending-";

    /// <summary>Member document id used until the person signs in with this email.</summary>
    public static string PendingId(string emailKey) => PendingPrefix + emailKey;

    public static bool IsPendingId(string? uid) =>
        uid is not null && uid.StartsWith(PendingPrefix, StringComparison.Ordinal);
}

public static class MemberRoles
{
    public const string Admin = "admin";
    public const string Member = "member";
}
