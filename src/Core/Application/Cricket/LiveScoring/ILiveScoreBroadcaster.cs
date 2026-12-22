namespace FSH.WebApi.Application.Cricket.LiveScoring;

public interface ILiveScoreBroadcaster : ITransientService
{
    Task BroadcastMatchUpdateAsync(
        Guid matchId,
        Guid tournamentId,
        LiveScoreUpdatedNotification notification,
        CancellationToken cancellationToken);
}
