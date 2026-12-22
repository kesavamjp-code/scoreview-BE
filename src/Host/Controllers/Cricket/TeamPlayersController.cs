using FSH.WebApi.Application.Cricket.TeamPlayers;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TeamPlayersController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TeamPlayers)]
    [OpenApiOperation("Search team squad players using available filters.", "")]
    public Task<PaginationResponse<TeamPlayerDto>> SearchAsync(
        SearchTeamPlayersRequest request)
        => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TeamPlayers)]
    [OpenApiOperation("Get team player registration details.", "")]
    public Task<TeamPlayerDto> GetAsync(Guid id)
        => Mediator.Send(new GetTeamPlayerRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TeamPlayers)]
    [OpenApiOperation("Register a player in a team squad.", "")]
    public Task<Guid> CreateAsync(CreateTeamPlayerRequest request)
        => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TeamPlayers)]
    [OpenApiOperation("Update team player squad registration.", "")]
    public async Task<ActionResult<Guid>> UpdateAsync(
        UpdateTeamPlayerRequest request,
        Guid id)
    {
        return id != request.Id
            ? BadRequest()
            : Ok(await Mediator.Send(request));
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TeamPlayers)]
    [OpenApiOperation("Remove a player from a team squad (soft delete).", "")]
    public Task<Guid> DeleteAsync(Guid id)
        => Mediator.Send(new DeleteTeamPlayerRequest(id));
}