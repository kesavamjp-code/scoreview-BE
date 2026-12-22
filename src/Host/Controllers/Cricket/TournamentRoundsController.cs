using FSH.WebApi.Application.Cricket.TournamentRounds;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentRoundsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentRounds)]
    [OpenApiOperation("Search tournament rounds.", "")]
    public Task<PaginationResponse<TournamentRoundDto>> SearchAsync(SearchTournamentRoundsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentRounds)]
    [OpenApiOperation("Get tournament round details.", "")]
    public Task<TournamentRoundDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTournamentRoundRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentRounds)]
    [OpenApiOperation("Create a tournament round.", "")]
    public Task<Guid> CreateAsync(CreateTournamentRoundRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentRounds)]
    [OpenApiOperation("Update a tournament round.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentRoundRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentRounds)]
    [OpenApiOperation("Delete a tournament round.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTournamentRoundRequest(id));
}
