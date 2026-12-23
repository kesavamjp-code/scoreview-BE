using FSH.WebApi.Application.Cricket.Matches;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchesController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.Matches)]
    [OpenApiOperation("Search matches using available filters.", "")]
    public Task<PaginationResponse<MatchDto>> SearchAsync(
        SearchMatchesRequest request)
        => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.Matches)]
    [OpenApiOperation("Get match details.", "")]
    public Task<MatchDto> GetAsync(Guid id)
        => Mediator.Send(new GetMatchRequest(id));

    [HttpGet("{matchId:guid}/squads")]
    [MustHavePermission(FSHAction.View, FSHResource.Matches)]
    [OpenApiOperation("Get batting and bowling squads for a match (uses MatchPlayingXI if configured, otherwise falls back to TeamPlayers).", "")]
    public Task<MatchSquadsDto> GetSquadsAsync(Guid matchId)
        => Mediator.Send(new GetMatchSquadsRequest(matchId));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.Matches)]
    [OpenApiOperation("Create a match.", "")]
    public Task<Guid> CreateAsync(CreateMatchRequest request)
        => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.Matches)]
    [OpenApiOperation("Update match details.", "")]
    public async Task<ActionResult<Guid>> UpdateAsync(
        UpdateMatchRequest request,
        Guid id)
    {
        return id != request.Id
            ? BadRequest()
            : Ok(await Mediator.Send(request));
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.Matches)]
    [OpenApiOperation("Delete a match (soft delete).", "")]
    public Task<Guid> DeleteAsync(Guid id)
        => Mediator.Send(new DeleteMatchRequest(id));
}