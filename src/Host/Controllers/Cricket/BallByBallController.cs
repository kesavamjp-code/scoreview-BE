
using FSH.WebApi.Application.Cricket.BallByBall;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class BallByBallController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.BallByBall)]
    [OpenApiOperation("Search ball-by-ball records.", "")]
    public Task<PaginationResponse<BallByBallDto>> SearchAsync(
        SearchBallByBallRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.BallByBall)]
    [OpenApiOperation("Get ball-by-ball record details.", "")]
    public Task<BallByBallDto> GetAsync(Guid id)
    {
        return Mediator.Send(new GetBallByBallRequest(id));
    }

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.BallByBall)]
    [OpenApiOperation("Create a ball-by-ball record.", "")]
    public Task<Guid> CreateAsync(CreateBallByBallRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.BallByBall)]
    [OpenApiOperation("Update a ball-by-ball record.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateBallByBallRequest request)
    {
        request.Id = id;

        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.BallByBall)]
    [OpenApiOperation("Delete a ball-by-ball record.", "")]
    public Task<Guid> DeleteAsync(Guid id)
    {
        return Mediator.Send(new DeleteBallByBallRequest(id));
    }
}
