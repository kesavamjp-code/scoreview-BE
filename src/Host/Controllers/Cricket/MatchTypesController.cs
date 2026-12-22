using FSH.WebApi.Application.Cricket.Masters;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchTypesController : VersionedApiController
{
    [HttpGet]
    [MustHavePermission(FSHAction.View, FSHResource.MatchTypes)]
    [OpenApiOperation("Get all active match types.", "")]
    public Task<List<MatchTypeDto>> GetAllAsync() => Mediator.Send(new GetAllMatchTypesRequest());

    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchTypes)]
    [OpenApiOperation("Search match types.", "")]
    public Task<PaginationResponse<MatchTypeDto>> SearchAsync(SearchMatchTypesRequest request) => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchTypes)]
    [OpenApiOperation("Get match type details.", "")]
    public Task<MatchTypeDto> GetAsync(Guid id) => Mediator.Send(new GetMatchTypeRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchTypes)]
    [OpenApiOperation("Create a match type.", "")]
    public Task<Guid> CreateAsync(CreateMatchTypeRequest request) => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchTypes)]
    [OpenApiOperation("Update a match type.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchTypeRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchTypes)]
    [OpenApiOperation("Delete a match type.", "")]
    public Task<Guid> DeleteAsync(Guid id) => Mediator.Send(new DeleteMatchTypeRequest(id));
}
