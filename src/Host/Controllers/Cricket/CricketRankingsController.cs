using FSH.WebApi.Application.Cricket.Rankings;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class CricketRankingsController : VersionedApiController
{
    // ==================== CONFIG ====================
    [HttpGet("config")]
    [MustHavePermission(FSHAction.View, FSHResource.RankingPointsConfig)]
    [OpenApiOperation("Get ranking points configurations (global, format-wise, or tournament-specific).", "")]
    public Task<List<RankingPointsConfigDto>> GetConfigsAsync([FromQuery] Guid? tournamentId = null, [FromQuery] string? format = null) =>
        Mediator.Send(new GetRankingPointsConfigsRequest(tournamentId, format));

    [HttpPost("config")]
    [MustHavePermission(FSHAction.Create, FSHResource.RankingPointsConfig)]
    [OpenApiOperation("Create ranking points configuration.", "")]
    public Task<Guid> CreateConfigAsync(CreateRankingPointsConfigRequest request) =>
        Mediator.Send(request);

    [HttpPut("config/{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.RankingPointsConfig)]
    [OpenApiOperation("Update ranking points configuration.", "")]
    public Task<Guid> UpdateConfigAsync(Guid id, UpdateRankingPointsConfigRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("config/{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.RankingPointsConfig)]
    [OpenApiOperation("Delete ranking points configuration.", "")]
    public Task<Guid> DeleteConfigAsync(Guid id) =>
        Mediator.Send(new DeleteRankingPointsConfigRequest(id));

    // ==================== MATCH-WISE RANKINGS ====================
    [HttpGet("matches/{matchId:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketRankings)]
    [OpenApiOperation("Get player ranking points for a single match (with Player of the Match).", "")]
    public Task<MatchPlayerRankingsDto> GetMatchRankingsAsync(Guid matchId) =>
        Mediator.Send(new GetMatchRankingsRequest(matchId));

    [HttpPost("matches/{matchId:guid}/recalculate")]
    [MustHavePermission(FSHAction.Generate, FSHResource.CricketRankings)]
    [OpenApiOperation("Recalculate player ranking points for a match.", "")]
    public Task<MatchPlayerRankingsDto> RecalculateMatchAsync(Guid matchId) =>
        Mediator.Send(new RecalculateMatchRankingsRequest(matchId));

    // ==================== TOURNAMENT AWARDS & EVERY GAME LIST ====================
    [HttpGet("tournaments/{tournamentId:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketRankings)]
    [OpenApiOperation("Get tournament rankings: Player of the Series, Best Batter, Best Bowler, Best All-Rounder, Best Fielder, plus every match's player point list.", "")]
    public Task<TournamentAwardsRankingDto> GetTournamentRankingsAsync(Guid tournamentId, [FromQuery] int top = 10) =>
        Mediator.Send(new GetTournamentRankingsRequest(tournamentId, top));

    [HttpPost("tournaments/{tournamentId:guid}/recalculate")]
    [MustHavePermission(FSHAction.Generate, FSHResource.CricketRankings)]
    [OpenApiOperation("Recalculate player ranking points for every match in a tournament.", "")]
    public Task<TournamentAwardsRankingDto> RecalculateTournamentAsync(Guid tournamentId, [FromQuery] int top = 10) =>
        Mediator.Send(new RecalculateTournamentRankingsRequest(tournamentId, top));

    // ==================== FORMAT-BASED & OVERALL PLAYER RANKINGS ====================
    [HttpGet("players")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketRankings)]
    [OpenApiOperation("Get player rankings by format (e.g. T20, T10, ODI) or Overall across all formats.", "")]
    public Task<PlayerGlobalRankingsDto> GetPlayerRankingsAsync([FromQuery] string? format = null, [FromQuery] int top = 50) =>
        Mediator.Send(new GetPlayerRankingsRequest(format, top));

    // ==================== FORMAT-BASED & OVERALL TEAM RANKINGS ====================
    [HttpGet("teams")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketRankings)]
    [OpenApiOperation("Get team rankings based on points, win/loss history, win %, and form guide (format-wise, tournament-wise, or Overall).", "")]
    public Task<TeamRankingsResponseDto> GetTeamRankingsAsync(
        [FromQuery] string? format = null,
        [FromQuery] Guid? tournamentId = null,
        [FromQuery] int top = 50) =>
        Mediator.Send(new GetTeamRankingsRequest(format, tournamentId, top));
}
