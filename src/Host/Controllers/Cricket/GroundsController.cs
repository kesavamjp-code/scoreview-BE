using FSH.WebApi.Application.Cricket.Masters;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class GroundsController : VersionedApiController
{
    [HttpGet]
    [MustHavePermission(FSHAction.View, FSHResource.Grounds)]
    [OpenApiOperation("Get all active grounds for dropdowns.", "")]
    public Task<List<GroundDto>> GetAllAsync() => Mediator.Send(new GetAllGroundsRequest());

    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.Grounds)]
    [OpenApiOperation("Search grounds.", "")]
    public Task<PaginationResponse<GroundDto>> SearchAsync(SearchGroundsRequest request) => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.Grounds)]
    [OpenApiOperation("Get ground details.", "")]
    public Task<GroundDto> GetAsync(Guid id) => Mediator.Send(new GetGroundRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.Grounds)]
    [OpenApiOperation("Create a ground.", "")]
    public Task<Guid> CreateAsync(CreateGroundRequest request) => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.Grounds)]
    [OpenApiOperation("Update a ground.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateGroundRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.Grounds)]
    [OpenApiOperation("Delete a ground.", "")]
    public Task<Guid> DeleteAsync(Guid id) => Mediator.Send(new DeleteGroundRequest(id));
}
