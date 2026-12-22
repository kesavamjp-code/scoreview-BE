using FSH.WebApi.Application.Cricket.TournamentGroups;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentGroupsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentGroups)]
    [OpenApiOperation("Search tournament groups.", "")]
    public Task<PaginationResponse<TournamentGroupDto>> SearchAsync(SearchTournamentGroupsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentGroups)]
    [OpenApiOperation("Get tournament group details.", "")]
    public Task<TournamentGroupDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTournamentGroupRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentGroups)]
    [OpenApiOperation("Create a tournament group.", "")]
    public Task<Guid> CreateAsync(CreateTournamentGroupRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentGroups)]
    [OpenApiOperation("Update a tournament group.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentGroupRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentGroups)]
    [OpenApiOperation("Delete a tournament group.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTournamentGroupRequest(id));
}
