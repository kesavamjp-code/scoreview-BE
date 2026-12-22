using FSH.WebApi.Application.Cricket.MatchToss;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchTossController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchToss)]
    [OpenApiOperation("Search match toss records.", "")]
    public Task<PaginationResponse<MatchTossDto>> SearchAsync(SearchMatchTossRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchToss)]
    [OpenApiOperation("Get match toss details.", "")]
    public Task<MatchTossDto> GetAsync(Guid id) =>
        Mediator.Send(new GetMatchTossRequest(id));

    [HttpGet("match/{matchId:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchToss)]
    [OpenApiOperation("Get toss details for a match.", "")]
    public Task<MatchTossDto> GetByMatchAsync(Guid matchId) =>
        Mediator.Send(new GetMatchTossByMatchRequest(matchId));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchToss)]
    [OpenApiOperation("Record a match toss (auto-resolves batting/bowling order).", "")]
    public Task<Guid> CreateAsync(CreateMatchTossRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchToss)]
    [OpenApiOperation("Update a match toss record.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchTossRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchToss)]
    [OpenApiOperation("Delete a match toss record.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteMatchTossRequest(id));
}
