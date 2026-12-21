using Krona.Groups.Models;
using Krona.Groups.Services;
using Raski.Models;

namespace Raski.Services;

public sealed class TripCostService(
    ITripService tripService,
    IHouseholdService householdService,
    IAuthService authService,
    IGroupService groupService,
    IExpenseService expenseService,
    IPaymentService paymentService,
    IParticipantLinker participantLinker) : ITripCostService
{
    // Children have no e-mail to be recognized by, so their participants get an id from the child's.
    private const string ChildParticipantPrefix = "raski-child-";

    private const int MaxGroupNameLength = 100;

    public Task<IReadOnlyList<Group>> GetMyGroupsAsync(CancellationToken ct = default) =>
        groupService.GetMyGroupsAsync(ct);

    public Task<Group?> GetGroupAsync(string groupId, CancellationToken ct = default) =>
        groupService.GetAsync(groupId, ct);

    /// <summary>Whether the participant is a trip's child that Raski added to the group.</summary>
    public static bool IsChild(Participant participant) =>
        participant.Id.StartsWith(ChildParticipantPrefix, StringComparison.Ordinal);

    public async Task<IReadOnlyList<Child>> GetAttendingChildrenAsync(string tripId, CancellationToken ct = default) =>
        await AttendingChildrenAsync(tripId, await tripService.GetMembersAsync(tripId, ct), ct);

    public async Task<string> CreateGroupAsync(Trip trip, bool includeChildren, CancellationToken ct = default)
    {
        var me = authService.Current ?? throw new InvalidOperationException("Ingen användare är inloggad.");
        var members = await tripService.GetMembersAsync(trip.Id, ct);
        var children = includeChildren ? await AttendingChildrenAsync(trip.Id, members, ct) : [];

        // The creator becomes the group's owner and must be a participant linked to their account.
        var group = new Group
        {
            Name = GroupName(trip),
            Participants = [new Participant { Id = NewParticipantId(), Name = me.DisplayName, Email = me.Email, Uid = me.Uid }]
        };
        AddMissing(group, members, children);

        var groupId = await groupService.SaveAsync(group, ct);
        await tripService.SetKronaGroupAsync(trip.Id, groupId, includeChildren, ct);
        trip.KronaGroupId = groupId;
        trip.KronaIncludesChildren = includeChildren;
        return groupId;
    }

    public async Task<TripCostSync> LinkGroupAsync(Trip trip, string groupId, bool includeChildren, CancellationToken ct = default)
    {
        _ = await groupService.GetAsync(groupId, ct)
            ?? throw new InvalidOperationException("Gruppen finns inte, eller så är du inte med i den.");

        await tripService.SetKronaGroupAsync(trip.Id, groupId, includeChildren, ct);
        trip.KronaGroupId = groupId;
        trip.KronaIncludesChildren = includeChildren;
        return await SyncAsync(trip, ct);
    }

    public async Task UnlinkAsync(Trip trip, CancellationToken ct = default)
    {
        await tripService.SetKronaGroupAsync(trip.Id, null, false, ct);
        trip.KronaGroupId = null;
        trip.KronaIncludesChildren = false;
    }

    public async Task<TripCostSync> IncludeChildrenAsync(Trip trip, CancellationToken ct = default)
    {
        if (trip.KronaGroupId is not { } groupId)
        {
            return TripCostSync.None;
        }

        await tripService.SetKronaGroupAsync(trip.Id, groupId, includesChildren: true, ct);
        trip.KronaIncludesChildren = true;
        return await SyncAsync(trip, ct);
    }

    public Task LinkMyAccountAsync(CancellationToken ct = default) =>
        authService.Current is { } me
            ? participantLinker.LinkAsync(me.Uid, me.Email, me.EmailVerified, ct)
            : Task.CompletedTask;

    public async Task<TripCostSync> AddMissingParticipantsAsync(string tripId, CancellationToken ct = default) =>
        await tripService.GetAsync(tripId, ct) is { KronaGroupId: not null } trip
            ? await SyncAsync(trip, ct)
            : TripCostSync.None;

    public async Task<bool> RemoveParticipantAsync(string tripId, TripMember member, CancellationToken ct = default)
    {
        if (await tripService.GetAsync(tripId, ct) is not { KronaGroupId: { } groupId }
            || await groupService.GetAsync(groupId, ct) is not { } group
            || FindMember(group, member, new HashSet<string>()) is not { } participant
            || group.IsOwner(participant.Uid)
            || !group.Can(authService.Current?.Uid, GroupAction.RemoveParticipants))
        {
            return false;
        }

        // Someone in expenses or payments stays, or the balances would no longer add up.
        var expenses = await expenseService.GetForGroupAsync(groupId, ct);
        var payments = await paymentService.GetForGroupAsync(groupId, ct);
        if (ParticipantUsage.IsInUse(participant.Id, expenses, payments))
        {
            return false;
        }

        var updated = GroupChanges.Clone(group);
        updated.Participants.RemoveAll(p => p.Id == participant.Id);
        await groupService.SaveAsync(updated, ct);
        return true;
    }

    private async Task<TripCostSync> SyncAsync(Trip trip, CancellationToken ct)
    {
        if (trip.KronaGroupId is not { } groupId || await groupService.GetAsync(groupId, ct) is not { } group)
        {
            return TripCostSync.None;
        }

        var members = await tripService.GetMembersAsync(trip.Id, ct);
        var children = trip.KronaIncludesChildren ? await AttendingChildrenAsync(trip.Id, members, ct) : [];

        var updated = GroupChanges.Clone(group);
        var missing = AddMissing(updated, members, children);
        if (missing == 0)
        {
            return TripCostSync.None;
        }

        if (!group.Can(authService.Current?.Uid, GroupAction.AddParticipants))
        {
            return new TripCostSync(0, missing);
        }

        await groupService.SaveAsync(updated, ct);
        return new TripCostSync(missing, 0);
    }

    /// <summary>
    /// Adds the members and children who have no participant in <paramref name="group"/>. Participants are added
    /// without an account: Krona links each one when its person signs in with the e-mail.
    /// </summary>
    private static int AddMissing(Group group, IEnumerable<TripMember> members, IEnumerable<Child> children)
    {
        HashSet<string> matched = [];
        List<Participant> added = [];

        foreach (var member in members)
        {
            if (FindMember(group, member, matched) is { } existing)
            {
                matched.Add(existing.Id);
                continue;
            }

            var email = member.Email.Trim().ToLowerInvariant();
            added.Add(new Participant
            {
                Id = NewParticipantId(),
                Name = string.IsNullOrWhiteSpace(member.DisplayName) ? email : member.DisplayName.Trim(),
                Email = email.Length == 0 ? null : email
            });
        }

        foreach (var child in children)
        {
            if (FindChild(group, child, matched) is { } existing)
            {
                matched.Add(existing.Id);
                continue;
            }

            added.Add(new Participant { Id = ChildParticipantPrefix + child.Id, Name = child.Name.Trim() });
        }

        group.Participants.AddRange(added);
        return added.Count;
    }

    private static Participant? FindMember(Group group, TripMember member, IReadOnlySet<string> taken)
    {
        var email = member.Email.Trim();
        return group.Participants.FirstOrDefault(p => !taken.Contains(p.Id)
            && ((!member.IsPending && p.Uid == member.Uid)
                || (email.Length > 0 && string.Equals(p.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase))));
    }

    // A child added in Krona by hand is recognized by name, as a participant without e-mail or account.
    private static Participant? FindChild(Group group, Child child, IReadOnlySet<string> taken) =>
        group.Participants.FirstOrDefault(p => !taken.Contains(p.Id) && p.Id == ChildParticipantPrefix + child.Id)
        ?? group.Participants.FirstOrDefault(p => !taken.Contains(p.Id)
            && p.Uid is null
            && string.IsNullOrWhiteSpace(p.Email)
            && string.Equals(p.Name.Trim(), child.Name.Trim(), StringComparison.CurrentCultureIgnoreCase));

    private async Task<List<Child>> AttendingChildrenAsync(string tripId, IReadOnlyList<TripMember> members, CancellationToken ct)
    {
        var uids = members.Where(m => !m.IsPending).Select(m => m.Uid).ToList();
        if (uids.Count == 0)
        {
            return [];
        }

        var households = await householdService.GetForMembersAsync(uids, ct);
        var excluded = await householdService.GetExcludedChildIdsAsync(tripId, ct);

        // The same household per participant as the participant list on the trip shows.
        return [.. uids
            .Select(uid => households.Where(h => h.MemberUids.Contains(uid)).ToList())
            .Where(mine => mine.Count > 0)
            .Select(HouseholdService.PickPrimary)
            .DistinctBy(h => h.Id)
            .SelectMany(h => h.Children)
            .DistinctBy(c => c.Id)
            .Where(c => !excluded.Contains(c.Id))
            .OrderBy(c => c.BirthDate)];
    }

    private static string GroupName(Trip trip)
    {
        var name = string.IsNullOrWhiteSpace(trip.Name) ? "Resa" : trip.Name.Trim();
        return name.Length <= MaxGroupNameLength ? name : name[..MaxGroupNameLength];
    }

    private static string NewParticipantId() => Guid.NewGuid().ToString("N");
}
