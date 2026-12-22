using FSH.WebApi.Application.Cricket.LiveScoring;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class LiveScoreController : VersionedApiController
{
    [HttpPost("record-ball")]
    [MustHavePermission(FSHAction.Create, FSHResource.BallByBall)]
    [OpenApiOperation("Record a ball-by-ball delivery, auto-update innings/stats/commentary, broadcast via SignalR, and return updated live scoreboard.", "")]
    public Task<MatchScoreboardDto> RecordBallAsync(RecordBallRequest request) =>
        Mediator.Send(request);

    [HttpGet("match/{matchId:guid}/scoreboard")]
    [MustHavePermission(FSHAction.View, FSHResource.LiveMatchScore)]
    [OpenApiOperation("Get complete live scoreboard for a match.", "")]
    public Task<MatchScoreboardDto> GetScoreboardAsync(Guid matchId) =>
        Mediator.Send(new GetMatchScoreboardRequest(matchId));

    [HttpGet("match/{matchId:guid}/scorecard")]
    [MustHavePermission(FSHAction.View, FSHResource.LiveMatchScore)]
    [OpenApiOperation("Get full match scorecard (batting, bowling, extras, fall of wickets, officials, awards).", "")]
    public Task<MatchScorecardDto> GetScorecardAsync(Guid matchId) =>
        Mediator.Send(new GetMatchScorecardRequest(matchId));

    [HttpPost("match/{matchId:guid}/recalculate")]
    [MustHavePermission(FSHAction.Update, FSHResource.LiveMatchScore)]
    [OpenApiOperation("Recalculate innings, player/team stats, and live scoreboard from ball-by-ball data and broadcast via SignalR.", "")]
    public Task<MatchScoreboardDto> RecalculateAsync(Guid matchId, [FromQuery] bool broadcast = true) =>
        Mediator.Send(new RecalculateMatchScoreRequest(matchId, broadcast));

    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.LiveMatchScore)]
    [OpenApiOperation("Search live match score snapshots.", "")]
    public Task<PaginationResponse<LiveMatchScoreDto>> SearchAsync(SearchLiveMatchScoresRequest request) =>
        Mediator.Send(request);

    [HttpPost("player-stats/search")]
    [MustHavePermission(FSHAction.Search, FSHResource.PlayerMatchStatistics)]
    [OpenApiOperation("Search per-match player batting/bowling statistics.", "")]
    public Task<PaginationResponse<PlayerMatchStatisticsDto>> SearchPlayerStatsAsync(SearchPlayerMatchStatisticsRequest request) =>
        Mediator.Send(request);

    [HttpPost("team-stats/search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TeamMatchStatistics)]
    [OpenApiOperation("Search per-match team innings statistics.", "")]
    public Task<PaginationResponse<TeamMatchStatisticsDto>> SearchTeamStatsAsync(SearchTeamMatchStatisticsRequest request) =>
        Mediator.Send(request);
}
