
using FSH.WebApi.Application.Cricket.MatchPlayingXI;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchPlayingXIController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchPlayingXI)]
    [OpenApiOperation("Search match playing XI entries.", "")]
    public Task<PaginationResponse<MatchPlayingXIDto>> SearchAsync(
        SearchMatchPlayingXIRequest request)
        => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchPlayingXI)]
    [OpenApiOperation("Get match playing XI details.", "")]
    public Task<MatchPlayingXIDto> GetAsync(Guid id)
        => Mediator.Send(new GetMatchPlayingXIRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchPlayingXI)]
    [OpenApiOperation("Add a player to match playing XI.", "")]
    public Task<Guid> CreateAsync(CreateMatchPlayingXIRequest request)
        => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchPlayingXI)]
    [OpenApiOperation("Update match playing XI player details.", "")]
    public async Task<ActionResult<Guid>> UpdateAsync(
        UpdateMatchPlayingXIRequest request,
        Guid id)
    {
        return id != request.Id
            ? BadRequest()
            : Ok(await Mediator.Send(request));
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchPlayingXI)]
    [OpenApiOperation("Remove a player from match playing XI.", "")]
    public Task<Guid> DeleteAsync(Guid id)
        => Mediator.Send(new DeleteMatchPlayingXIRequest(id));
}
