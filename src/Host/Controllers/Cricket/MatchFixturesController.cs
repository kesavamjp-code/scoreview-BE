using FSH.WebApi.Application.Cricket.MatchFixtures;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchFixturesController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchFixtures)]
    [OpenApiOperation("Search match fixtures.", "")]
    public Task<PaginationResponse<MatchFixtureDto>> SearchAsync(SearchMatchFixturesRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchFixtures)]
    [OpenApiOperation("Get match fixture details.", "")]
    public Task<MatchFixtureDto> GetAsync(Guid id) =>
        Mediator.Send(new GetMatchFixtureRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchFixtures)]
    [OpenApiOperation("Create a match fixture.", "")]
    public Task<Guid> CreateAsync(CreateMatchFixtureRequest request) =>
        Mediator.Send(request);

    [HttpPost("generate-group-fixtures")]
    [MustHavePermission(FSHAction.Generate, FSHResource.MatchFixtures)]
    [OpenApiOperation("Automatically generate round-robin fixtures for tournament groups (and optionally create Matches & Schedules).", "")]
    public Task<List<MatchFixtureDto>> GenerateGroupFixturesAsync(GenerateGroupFixturesRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchFixtures)]
    [OpenApiOperation("Update a match fixture.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchFixtureRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchFixtures)]
    [OpenApiOperation("Delete a match fixture.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteMatchFixtureRequest(id));
}
