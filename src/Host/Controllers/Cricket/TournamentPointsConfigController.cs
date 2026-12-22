using FSH.WebApi.Application.Cricket.TournamentPointsConfig;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentPointsConfigController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentPointsConfig)]
    [OpenApiOperation("Search tournament points configurations.", "")]
    public Task<PaginationResponse<TournamentPointsConfigDto>> SearchAsync(SearchTournamentPointsConfigRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentPointsConfig)]
    [OpenApiOperation("Get tournament points configuration details.", "")]
    public Task<TournamentPointsConfigDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTournamentPointsConfigRequest(id));

    [HttpGet("tournament/{tournamentId:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentPointsConfig)]
    [OpenApiOperation("Get points configuration for a tournament.", "")]
    public Task<TournamentPointsConfigDto> GetByTournamentAsync(Guid tournamentId) =>
        Mediator.Send(new GetTournamentPointsConfigByTournamentRequest(tournamentId));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentPointsConfig)]
    [OpenApiOperation("Create tournament points configuration.", "")]
    public Task<Guid> CreateAsync(CreateTournamentPointsConfigRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentPointsConfig)]
    [OpenApiOperation("Update tournament points configuration.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentPointsConfigRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentPointsConfig)]
    [OpenApiOperation("Delete tournament points configuration.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTournamentPointsConfigRequest(id));
}
