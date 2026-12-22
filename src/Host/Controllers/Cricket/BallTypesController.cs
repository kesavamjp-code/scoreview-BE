using FSH.WebApi.Application.Cricket.Masters;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class BallTypesController : VersionedApiController
{
    [HttpGet]
    [MustHavePermission(FSHAction.View, FSHResource.BallTypes)]
    [OpenApiOperation("Get all active ball types.", "")]
    public Task<List<BallTypeDto>> GetAllAsync() => Mediator.Send(new GetAllBallTypesRequest());

    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.BallTypes)]
    [OpenApiOperation("Search ball types.", "")]
    public Task<PaginationResponse<BallTypeDto>> SearchAsync(SearchBallTypesRequest request) => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.BallTypes)]
    [OpenApiOperation("Get ball type details.", "")]
    public Task<BallTypeDto> GetAsync(Guid id) => Mediator.Send(new GetBallTypeRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.BallTypes)]
    [OpenApiOperation("Create a ball type.", "")]
    public Task<Guid> CreateAsync(CreateBallTypeRequest request) => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.BallTypes)]
    [OpenApiOperation("Update a ball type.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateBallTypeRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.BallTypes)]
    [OpenApiOperation("Delete a ball type.", "")]
    public Task<Guid> DeleteAsync(Guid id) => Mediator.Send(new DeleteBallTypeRequest(id));
}
