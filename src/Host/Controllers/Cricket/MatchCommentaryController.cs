using FSH.WebApi.Application.Cricket.MatchCommentary;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchCommentaryController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchCommentary)]
    [OpenApiOperation("Search match commentary.", "")]
    public Task<PaginationResponse<MatchCommentaryDto>> SearchAsync(SearchMatchCommentaryRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchCommentary)]
    [OpenApiOperation("Get commentary entry details.", "")]
    public Task<MatchCommentaryDto> GetAsync(Guid id) =>
        Mediator.Send(new GetMatchCommentaryRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchCommentary)]
    [OpenApiOperation("Create a commentary entry.", "")]
    public Task<Guid> CreateAsync(CreateMatchCommentaryRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchCommentary)]
    [OpenApiOperation("Update a commentary entry.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchCommentaryRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchCommentary)]
    [OpenApiOperation("Delete a commentary entry.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteMatchCommentaryRequest(id));
}
