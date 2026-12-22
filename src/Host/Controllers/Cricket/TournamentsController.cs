
using FSH.WebApi.Application.Cricket.Tournaments;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.Tournaments)]
    [OpenApiOperation("Search tournaments using available filters.", "")]
    public Task<PaginationResponse<TournamentDto>> SearchAsync(
        SearchTournamentsRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.Tournaments)]
    [OpenApiOperation("Get tournament details.", "")]
    public Task<TournamentDto> GetAsync(Guid id)
    {
        return Mediator.Send(new GetTournamentRequest(id));
    }

    [HttpGet("{id:guid}/overview")]
    [MustHavePermission(FSHAction.View, FSHResource.Tournaments)]
    [OpenApiOperation("Get full tournament overview after announcement including slot status, rules, applied teams, and player rosters.", "")]
    public Task<TournamentAnnouncementOverviewDto> GetOverviewAsync(Guid id, [FromQuery] string? status = null)
    {
        return Mediator.Send(new GetTournamentAnnouncementOverviewRequest(id, status));
    }

    [HttpGet("{id:guid}/teams-with-players")]
    [MustHavePermission(FSHAction.View, FSHResource.Tournaments)]
    [OpenApiOperation("Get all applied/registered teams for a tournament along with each team's full player details.", "")]
    public Task<List<TournamentAppliedTeamDetailDto>> GetTeamsWithPlayersAsync(Guid id, [FromQuery] string? status = null)
    {
        return Mediator.Send(new GetTournamentTeamsWithPlayersRequest(id, status));
    }

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.Tournaments)]
    [OpenApiOperation("Create a new tournament.", "")]
    public Task<Guid> CreateAsync(CreateTournamentRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.Tournaments)]
    [OpenApiOperation("Update a tournament.", "")]
    public async Task<ActionResult<Guid>> UpdateAsync(
        UpdateTournamentRequest request,
        Guid id)
    {
        return id != request.Id
            ? BadRequest()
            : Ok(await Mediator.Send(request));
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.Tournaments)]
    [OpenApiOperation("Delete a tournament (soft delete).", "")]
    public Task<Guid> DeleteAsync(Guid id)
    {
        return Mediator.Send(new DeleteTournamentRequest(id));
    }
}
