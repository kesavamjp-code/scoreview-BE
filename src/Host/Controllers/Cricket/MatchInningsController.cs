using FSH.WebApi.Application.Cricket.MatchInnings;
using FSH.WebApi.Shared.Authorization;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchInningsController : VersionedApiController
{
    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchInnings)]
    [OpenApiOperation("Create a match innings.", "")]
    public Task<Guid> CreateAsync(CreateMatchInningsRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchInnings)]
    [OpenApiOperation("Update a match innings.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchInningsRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchInnings)]
    [OpenApiOperation("Delete a match innings.", "")]
    public Task<Guid> DeleteAsync(Guid id)
    {
        return Mediator.Send(new DeleteMatchInningsRequest(id));
    }

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchInnings)]
    [OpenApiOperation("Get match innings details.", "")]
    public Task<MatchInningsDto> GetAsync(Guid id)
    {
        return Mediator.Send(new GetMatchInningsRequest(id));
    }

    [HttpGet]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchInnings)]
    [OpenApiOperation("Search match innings.", "")]
    public Task<PaginationResponse<MatchInningsDto>> SearchAsync([FromQuery] SearchMatchInningsRequest request)
    {
        return Mediator.Send(request);
    }
}
