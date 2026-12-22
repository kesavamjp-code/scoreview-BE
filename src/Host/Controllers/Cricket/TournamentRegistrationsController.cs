using FSH.WebApi.Application.Cricket.TournamentRegistrations;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentRegistrationsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentRegistrations)]
    [OpenApiOperation("Search tournament registrations.", "")]
    public Task<PaginationResponse<TournamentRegistrationDto>> SearchAsync(SearchTournamentRegistrationsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentRegistrations)]
    [OpenApiOperation("Get tournament registration details.", "")]
    public Task<TournamentRegistrationDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTournamentRegistrationRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentRegistrations)]
    [OpenApiOperation("Register a team for a tournament (self or organizer).", "")]
    public Task<Guid> CreateAsync(CreateTournamentRegistrationRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentRegistrations)]
    [OpenApiOperation("Update a tournament registration.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentRegistrationRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpPost("{id:guid}/approve")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentRegistrations)]
    [OpenApiOperation("Approve a tournament registration and add the team to TournamentTeams.", "")]
    public Task<Guid> ApproveAsync(Guid id, [FromBody] string? remarks = null) =>
        Mediator.Send(new ApproveTournamentRegistrationRequest(id, remarks));

    [HttpPost("{id:guid}/reject")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentRegistrations)]
    [OpenApiOperation("Reject a tournament registration.", "")]
    public Task<Guid> RejectAsync(Guid id, [FromBody] string? reason = null) =>
        Mediator.Send(new RejectTournamentRegistrationRequest(id, reason));

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentRegistrations)]
    [OpenApiOperation("Delete a tournament registration.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTournamentRegistrationRequest(id));
}
