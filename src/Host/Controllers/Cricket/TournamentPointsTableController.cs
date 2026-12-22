using FSH.WebApi.Application.Cricket.TournamentPointsTable;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentPointsTableController : VersionedApiController
{
    [HttpGet("tournament/{tournamentId:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentPointsTable)]
    [OpenApiOperation("Get group-wise points table for a tournament.", "")]
    public Task<List<GroupPointsTableDto>> GetByTournamentAsync(Guid tournamentId, [FromQuery] Guid? groupId = null) =>
        Mediator.Send(new GetTournamentPointsTableRequest(tournamentId, groupId));

    [HttpGet("tournament/{tournamentId:guid}/standings")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentPointsTable)]
    [OpenApiOperation("Get ranked tournament standings (group-wise or overall).", "")]
    public Task<List<GroupPointsTableDto>> GetStandingsAsync(Guid tournamentId, [FromQuery] Guid? groupId = null) =>
        Mediator.Send(new GetTournamentPointsTableRequest(tournamentId, groupId));

    [HttpPost("tournament/{tournamentId:guid}/recalculate")]
    [MustHavePermission(FSHAction.Generate, FSHResource.TournamentPointsTable)]
    [OpenApiOperation("Recalculate points table and Net Run Rate from match results and configured rules.", "")]
    public Task<List<GroupPointsTableDto>> RecalculateAsync(Guid tournamentId) =>
        Mediator.Send(new RecalculatePointsTableRequest(tournamentId));

    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentPointsTable)]
    [OpenApiOperation("Search points table rows.", "")]
    public Task<PaginationResponse<TournamentPointsTableDto>> SearchAsync(SearchTournamentPointsTableRequest request) =>
        Mediator.Send(request);
}
