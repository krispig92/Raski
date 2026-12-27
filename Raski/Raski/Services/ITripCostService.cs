using Krona.Groups.Models;
using Raski.Models;

namespace Raski.Services;

/// <summary>
/// Keeps a trip's Krona group (B-057) in step with the trip's participants. Everything is written in Krona as
/// the signed-in user, so Krona's rules decide what is allowed: a change the user may not make is skipped.
/// </summary>
public interface ITripCostService
{
    /// <summary>The Krona groups the signed-in user is a member of, to link a trip to.</summary>
    Task<IReadOnlyList<Group>> GetMyGroupsAsync(CancellationToken ct = default);

    /// <summary>The group, or null when it doesn't exist or the signed-in user isn't a member.</summary>
    Task<Group?> GetGroupAsync(string groupId, CancellationToken ct = default);

    /// <summary>The trip's children who join it, from its participants' households.</summary>
    Task<IReadOnlyList<Child>> GetAttendingChildrenAsync(string tripId, CancellationToken ct = default);

    /// <summary>Creates a group named after the trip with its participants, and links the trip to it.</summary>
    Task<string> CreateGroupAsync(Trip trip, bool includeChildren, CancellationToken ct = default);

    /// <summary>Links the trip to a group the user is a member of and adds the trip's participants who are missing.</summary>
    Task<TripCostSync> LinkGroupAsync(Trip trip, string groupId, bool includeChildren, CancellationToken ct = default);

    /// <summary>Unlinks the trip. The group stays in Krona.</summary>
    Task UnlinkAsync(Trip trip, CancellationToken ct = default);

    /// <summary>Keeps the attending children in the group from now on, and adds them.</summary>
    Task<TripCostSync> IncludeChildrenAsync(Trip trip, CancellationToken ct = default);

    /// <summary>
    /// Joins the groups the signed-in user was added to by e-mail, so a participant who is already signed in can
    /// open the trip's costs straight away.
    /// </summary>
    Task LinkMyAccountAsync(CancellationToken ct = default);

    /// <summary>
    /// Adds the trip's participants (and attending children, when the trip includes them) who are missing from its
    /// group. Does nothing when the trip has no group or the user may not add participants to it.
    /// </summary>
    Task<TripCostSync> AddMissingParticipantsAsync(string tripId, CancellationToken ct = default);

    /// <summary>
    /// Takes a participant who left the trip out of its group, unless they appear in expenses or payments (also
    /// settled ones) or the user may not remove participants. Returns true when they were removed.
    /// </summary>
    Task<bool> RemoveParticipantAsync(string tripId, TripMember member, CancellationToken ct = default);
}

/// <summary>
/// How the group compares to the trip after a sync: <see cref="Added"/> were added now, and <see cref="Missing"/>
/// are still missing because the user may not add participants.
/// </summary>
public sealed record TripCostSync(int Added, int Missing)
{
    public static readonly TripCostSync None = new(0, 0);
}
