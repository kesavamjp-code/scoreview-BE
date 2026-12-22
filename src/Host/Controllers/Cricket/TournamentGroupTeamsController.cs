using FSH.WebApi.Application.Cricket.TournamentGroupTeams;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentGroupTeamsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentGroupTeams)]
    [OpenApiOperation("Search teams assigned to tournament groups.", "")]
    public Task<PaginationResponse<TournamentGroupTeamDto>> SearchAsync(SearchTournamentGroupTeamsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentGroupTeams)]
    [OpenApiOperation("Get tournament group team details.", "")]
    public Task<TournamentGroupTeamDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTournamentGroupTeamRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentGroupTeams)]
    [OpenApiOperation("Assign a team to a tournament group.", "")]
    public Task<Guid> CreateAsync(CreateTournamentGroupTeamRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentGroupTeams)]
    [OpenApiOperation("Update a tournament group team assignment.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentGroupTeamRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentGroupTeams)]
    [OpenApiOperation("Remove a team from a tournament group.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTournamentGroupTeamRequest(id));
}
