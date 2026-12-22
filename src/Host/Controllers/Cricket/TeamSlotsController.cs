using FSH.WebApi.Application.Cricket.TeamSlots;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TeamSlotsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TeamSlots)]
    [OpenApiOperation("Search tournament team slots.", "")]
    public Task<PaginationResponse<TeamSlotDto>> SearchAsync(SearchTeamSlotsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TeamSlots)]
    [OpenApiOperation("Get team slot details.", "")]
    public Task<TeamSlotDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTeamSlotRequest(id));

    [HttpGet("tournament/{tournamentId:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TeamSlots)]
    [OpenApiOperation("Get team slot configuration for a tournament.", "")]
    public Task<TeamSlotDto> GetByTournamentAsync(Guid tournamentId) =>
        Mediator.Send(new GetTeamSlotByTournamentRequest(tournamentId));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TeamSlots)]
    [OpenApiOperation("Create team slot configuration for a tournament.", "")]
    public Task<Guid> CreateAsync(CreateTeamSlotRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TeamSlots)]
    [OpenApiOperation("Update team slot configuration.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTeamSlotRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TeamSlots)]
    [OpenApiOperation("Delete team slot configuration.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTeamSlotRequest(id));
}
