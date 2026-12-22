using FSH.WebApi.Application.Common.Interfaces;
using FSH.WebApi.Application.Cricket.LiveScoring;
using FSH.WebApi.Shared.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FSH.WebApi.Infrastructure.Notifications;

[AllowAnonymous]
public class LiveScoreHub : Hub
{
    private readonly ILogger<LiveScoreHub> _logger;

    public LiveScoreHub(ILogger<LiveScoreHub> logger)
    {
        _logger = logger;
    }

    public static string MatchGroupName(Guid matchId) => $"match-{matchId}";
    public static string TournamentGroupName(Guid tournamentId) => $"tournament-{tournamentId}";

    public async Task JoinMatchGroup(Guid matchId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, MatchGroupName(matchId));
        _logger.LogInformation("Client {ConnectionId} joined live match group {MatchId}", Context.ConnectionId, matchId);
    }

    public async Task LeaveMatchGroup(Guid matchId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, MatchGroupName(matchId));
    }

    public async Task JoinTournamentGroup(Guid tournamentId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, TournamentGroupName(tournamentId));
        _logger.LogInformation("Client {ConnectionId} joined tournament group {TournamentId}", Context.ConnectionId, tournamentId);
    }

    public async Task LeaveTournamentGroup(Guid tournamentId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, TournamentGroupName(tournamentId));
    }
}

public class LiveScoreBroadcaster : ILiveScoreBroadcaster
{
    private readonly IHubContext<LiveScoreHub> _liveScoreHubContext;
    private readonly INotificationSender _notificationSender;

    public LiveScoreBroadcaster(
        IHubContext<LiveScoreHub> liveScoreHubContext,
        INotificationSender notificationSender)
    {
        _liveScoreHubContext = liveScoreHubContext;
        _notificationSender = notificationSender;
    }

    public async Task BroadcastMatchUpdateAsync(
        Guid matchId,
        Guid tournamentId,
        LiveScoreUpdatedNotification notification,
        CancellationToken cancellationToken)
    {
        // Broadcast to dedicated LiveScoreHub match & tournament groups
        await _liveScoreHubContext.Clients
            .Group(LiveScoreHub.MatchGroupName(matchId))
            .SendAsync("ScoreUpdated", notification, cancellationToken);

        await _liveScoreHubContext.Clients
            .Group(LiveScoreHub.TournamentGroupName(tournamentId))
            .SendAsync("ScoreUpdated", notification, cancellationToken);

        // Also broadcast to existing NotificationHub tenant group so existing SignalR clients receive updates
        await _notificationSender.SendToAllAsync(notification, cancellationToken);
    }
}
