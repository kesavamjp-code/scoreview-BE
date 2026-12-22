using FSH.WebApi.Application.Cricket.History;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class CricketHistoryController : VersionedApiController
{
    [HttpGet("players/{playerId:guid}/matches")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketHistory)]
    [OpenApiOperation("Get a player's match-by-match history.", "")]
    public Task<List<PlayerMatchHistoryItemDto>> GetPlayerMatchesAsync(Guid playerId, [FromQuery] Guid? tournamentId = null) =>
        Mediator.Send(new GetPlayerMatchHistoryRequest(playerId, tournamentId));

    [HttpGet("players/{playerId:guid}/career")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketHistory)]
    [OpenApiOperation("Get a player's overall career statistics (batting, bowling, fielding, awards).", "")]
    public Task<PlayerCareerStatisticsDto> GetPlayerCareerAsync(Guid playerId, [FromQuery] Guid? tournamentId = null) =>
        Mediator.Send(new GetPlayerCareerStatisticsRequest(playerId, tournamentId));

    [HttpGet("teams/{teamId:guid}/matches")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketHistory)]
    [OpenApiOperation("Get a team's match history.", "")]
    public Task<List<TeamMatchHistoryItemDto>> GetTeamMatchesAsync(Guid teamId, [FromQuery] Guid? tournamentId = null) =>
        Mediator.Send(new GetTeamMatchHistoryRequest(teamId, tournamentId));

    [HttpGet("teams/{teamId:guid}/stats")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketHistory)]
    [OpenApiOperation("Get a team's overall performance statistics.", "")]
    public Task<TeamStatisticsDto> GetTeamStatsAsync(Guid teamId, [FromQuery] Guid? tournamentId = null) =>
        Mediator.Send(new GetTeamStatisticsRequest(teamId, tournamentId));

    [HttpGet("tournaments/{tournamentId:guid}/leaderboards")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketHistory)]
    [OpenApiOperation("Get tournament leaderboards (top scorers, wicket takers, sixes, strike rates, economies).", "")]
    public Task<TournamentLeaderboardDto> GetLeaderboardsAsync(Guid tournamentId, [FromQuery] int top = 10) =>
        Mediator.Send(new GetTournamentLeaderboardsRequest(tournamentId, top));
}
