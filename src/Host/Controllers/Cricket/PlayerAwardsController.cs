using FSH.WebApi.Application.Cricket.PlayerAwards;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class PlayerAwardsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.PlayerAwards)]
    [OpenApiOperation("Search player awards.", "")]
    public Task<PaginationResponse<PlayerAwardDto>> SearchAsync(SearchPlayerAwardsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.PlayerAwards)]
    [OpenApiOperation("Get player award details.", "")]
    public Task<PlayerAwardDto> GetAsync(Guid id) =>
        Mediator.Send(new GetPlayerAwardRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.PlayerAwards)]
    [OpenApiOperation("Assign an award to a player.", "")]
    public Task<Guid> CreateAsync(CreatePlayerAwardRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.PlayerAwards)]
    [OpenApiOperation("Update a player award.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdatePlayerAwardRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.PlayerAwards)]
    [OpenApiOperation("Delete a player award.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeletePlayerAwardRequest(id));
}
