using FSH.WebApi.Application.Cricket.Players;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class PlayersController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.Players)]
    [OpenApiOperation("Search players using available filters.", "")]
    public Task<PaginationResponse<PlayerDto>> SearchAsync(SearchPlayersRequest request)
        => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.Players)]
    [OpenApiOperation("Get player details.", "")]
    public Task<PlayerDto> GetAsync(Guid id)
        => Mediator.Send(new GetPlayerRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.Players)]
    [OpenApiOperation("Create a player.", "")]
    public Task<Guid> CreateAsync(CreatePlayerRequest request)
        => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.Players)]
    [OpenApiOperation("Update player details.", "")]
    public async Task<ActionResult<Guid>> UpdateAsync(
        UpdatePlayerRequest request,
        Guid id)
    {
        return id != request.Id
            ? BadRequest()
            : Ok(await Mediator.Send(request));
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.Players)]
    [OpenApiOperation("Delete a player (soft delete).", "")]
    public Task<Guid> DeleteAsync(Guid id)
        => Mediator.Send(new DeletePlayerRequest(id));
}