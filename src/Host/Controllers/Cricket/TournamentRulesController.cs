using FSH.WebApi.Application.Cricket.TournamentRules;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentRulesController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentRules)]
    [OpenApiOperation("Search tournament rules.", "")]
    public Task<PaginationResponse<TournamentRulesDto>> SearchAsync(SearchTournamentRulesRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentRules)]
    [OpenApiOperation("Get tournament rules details.", "")]
    public Task<TournamentRulesDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTournamentRulesRequest(id));

    [HttpGet("tournament/{tournamentId:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentRules)]
    [OpenApiOperation("Get rules configured for a tournament.", "")]
    public Task<TournamentRulesDto> GetByTournamentAsync(Guid tournamentId) =>
        Mediator.Send(new GetTournamentRulesByTournamentRequest(tournamentId));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentRules)]
    [OpenApiOperation("Create tournament rules.", "")]
    public Task<Guid> CreateAsync(CreateTournamentRulesRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentRules)]
    [OpenApiOperation("Update tournament rules.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentRulesRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentRules)]
    [OpenApiOperation("Delete tournament rules.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTournamentRulesRequest(id));
}
