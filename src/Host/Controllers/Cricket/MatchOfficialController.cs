using FSH.WebApi.Application.Cricket.MatchOfficials;
using FSH.WebApi.Shared.Authorization;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchOfficialController : VersionedApiController
{
    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchOfficial)]
    [OpenApiOperation("Create a match official.", "")]
    public Task<Guid> CreateAsync(CreateMatchOfficialRequest request)
    {
        return Mediator.Send(request);
    }

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchOfficial)]
    [OpenApiOperation("Update a match official.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchOfficialRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchOfficial)]
    [OpenApiOperation("Delete a match official.", "")]
    public Task<Guid> DeleteAsync(Guid id)
    {
        return Mediator.Send(new DeleteMatchOfficialRequest(id));
    }

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchOfficial)]
    [OpenApiOperation("Get match official details.", "")]
    public Task<MatchOfficialDto> GetAsync(Guid id)
    {
        return Mediator.Send(new GetMatchOfficialRequest(id));
    }

    [HttpGet("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchOfficial)]
    [OpenApiOperation("Search match officials.", "")]
    public Task<PaginationResponse<MatchOfficialDto>> SearchAsync(
        [FromQuery] SearchMatchOfficialRequest request)
    {
        return Mediator.Send(request);
    }
}