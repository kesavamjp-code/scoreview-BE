using FSH.WebApi.Application.Cricket.MatchResult;
using FSH.WebApi.Shared.Authorization;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchResultController : VersionedApiController
{
    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchResult)]
    [OpenApiOperation("Create a match result.", "")]
    public Task<Guid> CreateAsync(CreateMatchResultRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchResult)]
    [OpenApiOperation("Update a match result.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchResultRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchResult)]
    [OpenApiOperation("Delete a match result.", "")]
    public Task<Guid> DeleteAsync(Guid id)
    {
        return Mediator.Send(new DeleteMatchResultRequest(id));
    }

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchResult)]
    [OpenApiOperation("Get match result details.", "")]
    public Task<MatchResultDto> GetAsync(Guid id)
    {
        return Mediator.Send(new GetMatchResultRequest(id));
    }

    [HttpGet("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchResult)]
    [OpenApiOperation("Search match results.", "")]
    public Task<PaginationResponse<MatchResultDto>> SearchAsync(
        [FromQuery] SearchMatchResultRequest request)
    {
        return Mediator.Send(request);
    }
}