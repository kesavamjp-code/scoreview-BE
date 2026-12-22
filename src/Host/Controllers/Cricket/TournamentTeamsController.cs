
using FSH.WebApi.Application.Cricket.TournamentTeams;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentTeamsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentTeams)]
    [OpenApiOperation("Search tournament teams using available filters.", "")]
    public Task<PaginationResponse<TournamentTeamDto>> SearchAsync(
        SearchTournamentTeamsRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentTeams)]
    [OpenApiOperation("Get tournament team registration details.", "")]
    public Task<TournamentTeamDto> GetAsync(Guid id)
    {
        return Mediator.Send(new GetTournamentTeamRequest(id));
    }

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentTeams)]
    [OpenApiOperation("Register a team in a tournament.", "")]
    public Task<Guid> CreateAsync(CreateTournamentTeamRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentTeams)]
    [OpenApiOperation("Update a tournament team registration.", "")]
    public async Task<ActionResult<Guid>> UpdateAsync(
        UpdateTournamentTeamRequest request,
        Guid id)
    {
        return id != request.Id
            ? BadRequest()
            : Ok(await Mediator.Send(request));
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentTeams)]
    [OpenApiOperation("Delete a tournament team registration (soft delete).", "")]
    public Task<Guid> DeleteAsync(Guid id)
    {
        return Mediator.Send(new DeleteTournamentTeamRequest(id));
    }
}
