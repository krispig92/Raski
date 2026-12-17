using System.Globalization;
using Raski.Models;
using Raski.Services.Firebase;

namespace Raski.Services;

/// <summary>
/// Polls live in trips/{tripId}/polls. Options and votes are separate
/// subcollections (one document each) so concurrent additions and votes
/// never overwrite each other.
/// </summary>
public sealed class PollService(FirebaseInterop interop, IAuthService authService, IActivityService activity) : IPollService
{
    private static string CollectionPath(string tripId) => $"trips/{tripId}/polls";
    private static string PollPath(string tripId, string pollId) => $"{CollectionPath(tripId)}/{pollId}";
    private static string OptionsPath(string tripId, string pollId) => $"{PollPath(tripId, pollId)}/options";
    private static string VotesPath(string tripId, string pollId) => $"{PollPath(tripId, pollId)}/votes";

    public async Task<IReadOnlyList<Poll>> GetAsync(string tripId, CancellationToken ct = default)
    {
        var documents = await interop.QueryAsync<PollDocument>(CollectionPath(tripId), ct: ct);
        var polls = documents.Select(d => d.ToModel(tripId)).ToList();

        await Task.WhenAll(polls.Select(async poll =>
        {
            var optionsTask = interop.QueryAsync<PollOptionDocument>(OptionsPath(tripId, poll.Id), ct: ct);
            var votesTask = interop.QueryAsync<PollVoteDocument>(VotesPath(tripId, poll.Id), ct: ct);

            poll.Options = [.. (await optionsTask).Select(o => o.ToModel()).OrderBy(o => o.Order)];
            // Only the voter may rewrite a vote, so votes can still point at options the creator has removed.
            var optionIds = poll.Options.Select(o => o.Id).ToHashSet();
            poll.Votes = [.. (await votesTask)
                .Select(v => v.ToModel())
                .Select(v => { v.OptionIds = [.. v.OptionIds.Where(optionIds.Contains)]; return v; })
                .Where(v => v.OptionIds.Count > 0)];
        }));

        return polls
            .OrderByDescending(p => p.CreatedAt, StringComparer.Ordinal)
            .ToList();
    }

    public async Task<string> CreateAsync(Poll poll, IEnumerable<string> optionTexts, CancellationToken ct = default)
    {
        var data = PollData(poll);
        data["createdAt"] = FirestoreFormat.UtcNow();
        data["createdByUid"] = authService.Current?.Uid ?? "";
        data["createdByName"] = authService.Current?.DisplayName ?? "";

        var pollId = await interop.AddDocumentAsync(CollectionPath(poll.TripId), data, ct);

        var order = 0;
        foreach (var text in optionTexts)
        {
            await AddOptionDocumentAsync(poll.TripId, pollId, text, order++, ct);
        }

        activity.Log(poll.TripId, new ActivityDraft(ActivityTypes.PollCreated, pollId, poll.Question));
        return pollId;
    }

    public async Task UpdateAsync(Poll poll, CancellationToken ct = default)
    {
        var path = PollPath(poll.TripId, poll.Id);
        var before = (await interop.TryGetDocumentPreferCacheAsync<PollDocument>(path, ct))?.ToModel(poll.TripId);

        await interop.SetDocumentAsync(path, PollData(poll), ct: ct);

        if (before is null)
        {
            return;
        }

        var drafts = new List<ActivityDraft>();

        if (before.Question.Trim() != poll.Question.Trim()
            || before.AllowMultiple != poll.AllowMultiple
            || (poll.AllowMultiple && before.MaxChoices != poll.MaxChoices)
            || before.AllowCustomOptions != poll.AllowCustomOptions
            || before.OneVotePerHousehold != poll.OneVotePerHousehold
            || before.Deadline != poll.Deadline)
        {
            drafts.Add(new(ActivityTypes.PollUpdated, poll.Id, poll.Question));
        }

        if (before.IsClosed != poll.IsClosed)
        {
            drafts.Add(new(poll.IsClosed ? ActivityTypes.PollClosed : ActivityTypes.PollReopened, poll.Id, poll.Question));
        }

        activity.Log(poll.TripId, [.. drafts]);
    }

    public async Task<PollOption> AddOptionAsync(string tripId, string pollId, string text, int order, CancellationToken ct = default)
    {
        var option = await AddOptionDocumentAsync(tripId, pollId, text, order, ct);
        activity.Log(tripId, async () =>
            [new ActivityDraft(ActivityTypes.PollOptionAdded, pollId, await QuestionAsync(tripId, pollId), Items: [option.Text])]);
        return option;
    }

    private async Task<PollOption> AddOptionDocumentAsync(string tripId, string pollId, string text, int order, CancellationToken ct)
    {
        var option = new PollOption
        {
            Text = text.Trim(),
            Order = order,
            AddedByUid = authService.Current?.Uid ?? "",
            AddedByName = authService.Current?.DisplayName ?? ""
        };

        var data = new Dictionary<string, object?>
        {
            ["text"] = option.Text,
            ["order"] = option.Order,
            ["addedByUid"] = option.AddedByUid,
            ["addedByName"] = option.AddedByName,
            ["createdAt"] = FirestoreFormat.UtcNow()
        };

        option.Id = await interop.AddDocumentAsync(OptionsPath(tripId, pollId), data, ct);
        return option;
    }

    public async Task UpdateOptionAsync(string tripId, string pollId, PollOption option, CancellationToken ct = default)
    {
        var path = $"{OptionsPath(tripId, pollId)}/{option.Id}";
        var before = await interop.TryGetDocumentPreferCacheAsync<PollOptionDocument>(path, ct);

        await interop.SetDocumentAsync(path, new Dictionary<string, object?>
        {
            ["text"] = option.Text.Trim(),
            ["order"] = option.Order,
            ["updatedAt"] = FirestoreFormat.UtcNow()
        }, ct: ct);

        // Saving the poll rewrites every option's order; only a new text is worth logging.
        if (before?.Text is { } oldText && oldText.Trim() != option.Text.Trim())
        {
            activity.Log(tripId, async () =>
                [new ActivityDraft(ActivityTypes.PollOptionRenamed, pollId, await QuestionAsync(tripId, pollId),
                    Items: [$"{oldText.Trim()} till {option.Text.Trim()}"])]);
        }
    }

    public async Task DeleteOptionAsync(string tripId, string pollId, string optionId, CancellationToken ct = default)
    {
        var path = $"{OptionsPath(tripId, pollId)}/{optionId}";
        var before = await interop.TryGetDocumentPreferCacheAsync<PollOptionDocument>(path, ct);

        await interop.DeleteDocumentAsync(path, ct);

        if (before is not null)
        {
            activity.Log(tripId, async () =>
                [new ActivityDraft(ActivityTypes.PollOptionRemoved, pollId, await QuestionAsync(tripId, pollId), Items: [before.Text ?? ""])]);
        }
    }

    public async Task<PollVote?> VoteAsync(string tripId, string pollId, IReadOnlyCollection<string> optionIds, string? householdId = null, CancellationToken ct = default)
    {
        var uid = authService.Current?.Uid ?? throw new InvalidOperationException("Not signed in.");
        var path = $"{VotesPath(tripId, pollId)}/{uid}";

        if (optionIds.Count == 0)
        {
            var hadVote = await interop.TryGetDocumentPreferCacheAsync<PollVoteDocument>(path, ct) is not null;

            await interop.DeleteDocumentAsync(path, ct);

            if (hadVote)
            {
                activity.Log(tripId, async () =>
                    [new ActivityDraft(ActivityTypes.PollVoteRemoved, pollId, await QuestionAsync(tripId, pollId))]);
            }

            return null;
        }

        var vote = new PollVote
        {
            VoterUid = uid,
            VoterName = authService.Current?.DisplayName ?? "",
            HouseholdId = householdId ?? "",
            OptionIds = [.. optionIds.Distinct()]
        };

        var data = new Dictionary<string, object?>
        {
            ["voterName"] = vote.VoterName,
            ["optionIds"] = vote.OptionIds,
            ["updatedAt"] = FirestoreFormat.UtcNow()
        };

        if (!string.IsNullOrEmpty(householdId))
        {
            data["householdId"] = householdId;
        }

        await interop.SetDocumentAsync(path, data, merge: false, ct: ct);

        activity.Log(tripId, async () =>
        {
            var options = await interop.QueryAsync<PollOptionDocument>(OptionsPath(tripId, pollId));
            var texts = options
                .Where(o => vote.OptionIds.Contains(o.Id))
                .OrderBy(o => o.Order)
                .Select(o => o.Text ?? "")
                .ToList();

            return [new ActivityDraft(ActivityTypes.PollVoted, pollId, await QuestionAsync(tripId, pollId), Items: texts)];
        });

        return vote;
    }

    public async Task DeleteVoteAsync(string tripId, string pollId, string voterUid, CancellationToken ct = default)
    {
        var path = $"{VotesPath(tripId, pollId)}/{voterUid}";
        var before = await interop.TryGetDocumentPreferCacheAsync<PollVoteDocument>(path, ct);

        await interop.DeleteDocumentAsync(path, ct);

        if (before is null)
        {
            return;
        }

        var own = voterUid == authService.Current?.Uid;

        activity.Log(tripId, async () =>
            [new ActivityDraft(
                own ? ActivityTypes.PollVoteRemoved : ActivityTypes.PollOtherVoteDeleted,
                pollId,
                await QuestionAsync(tripId, pollId),
                Items: own ? null : [before.VoterName ?? ""])]);
    }

    public async Task DeleteAsync(Poll poll, CancellationToken ct = default)
    {
        var votes = await interop.QueryAsync<PollVoteDocument>(VotesPath(poll.TripId, poll.Id), ct: ct);
        var options = await interop.QueryAsync<PollOptionDocument>(OptionsPath(poll.TripId, poll.Id), ct: ct);

        await Task.WhenAll(votes.Select(v => interop.DeleteDocumentAsync($"{VotesPath(poll.TripId, poll.Id)}/{v.Id}", ct)));
        await Task.WhenAll(options.Select(o => interop.DeleteDocumentAsync($"{OptionsPath(poll.TripId, poll.Id)}/{o.Id}", ct)));
        await interop.DeleteDocumentAsync(PollPath(poll.TripId, poll.Id), ct);
        activity.Log(poll.TripId, new ActivityDraft(ActivityTypes.PollDeleted, poll.Id, poll.Question));
    }

    private async Task<string> QuestionAsync(string tripId, string pollId) =>
        (await interop.TryGetDocumentPreferCacheAsync<PollDocument>(PollPath(tripId, pollId)))?.Question ?? "";

    private Dictionary<string, object?> PollData(Poll poll) => new()
    {
        ["question"] = poll.Question.Trim(),
        ["allowMultiple"] = poll.AllowMultiple,
        ["maxChoices"] = poll.AllowMultiple ? Math.Max(0, poll.MaxChoices) : 1,
        ["allowCustomOptions"] = poll.AllowCustomOptions,
        ["oneVotePerHousehold"] = poll.OneVotePerHousehold,
        ["deadline"] = poll.Deadline?.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
        ["closed"] = poll.IsClosed,
        ["updatedAt"] = FirestoreFormat.UtcNow(),
        ["updatedByUid"] = authService.Current?.Uid ?? ""
    };
}
