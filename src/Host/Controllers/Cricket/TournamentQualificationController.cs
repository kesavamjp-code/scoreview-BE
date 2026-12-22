using FSH.WebApi.Application.Cricket.TournamentQualification;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentQualificationController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentQualification)]
    [OpenApiOperation("Search tournament qualification records.", "")]
    public Task<PaginationResponse<TournamentQualificationDto>> SearchAsync(SearchTournamentQualificationsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentQualification)]
    [OpenApiOperation("Get tournament qualification details.", "")]
    public Task<TournamentQualificationDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTournamentQualificationRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentQualification)]
    [OpenApiOperation("Create a tournament qualification record.", "")]
    public Task<Guid> CreateAsync(CreateTournamentQualificationRequest request) =>
        Mediator.Send(request);

    [HttpPost("generate")]
    [MustHavePermission(FSHAction.Generate, FSHResource.TournamentQualification)]
    [OpenApiOperation("Automatically determine qualified teams from the current points table.", "")]
    public Task<List<TournamentQualificationDto>> GenerateAsync(GenerateTournamentQualificationsRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentQualification)]
    [OpenApiOperation("Update a tournament qualification record.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentQualificationRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentQualification)]
    [OpenApiOperation("Delete a tournament qualification record.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTournamentQualificationRequest(id));
}
