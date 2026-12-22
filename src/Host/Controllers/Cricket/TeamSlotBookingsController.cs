using FSH.WebApi.Application.Cricket.TeamSlotBookings;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TeamSlotBookingsController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TeamSlotBookings)]
    [OpenApiOperation("Search team slot bookings.", "")]
    public Task<PaginationResponse<TeamSlotBookingDto>> SearchAsync(SearchTeamSlotBookingsRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TeamSlotBookings)]
    [OpenApiOperation("Get team slot booking details.", "")]
    public Task<TeamSlotBookingDto> GetAsync(Guid id) =>
        Mediator.Send(new GetTeamSlotBookingRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TeamSlotBookings)]
    [OpenApiOperation("Book a tournament slot for a team.", "")]
    public Task<Guid> CreateAsync(CreateTeamSlotBookingRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TeamSlotBookings)]
    [OpenApiOperation("Update a team slot booking.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTeamSlotBookingRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpPost("{id:guid}/confirm")]
    [MustHavePermission(FSHAction.Update, FSHResource.TeamSlotBookings)]
    [OpenApiOperation("Confirm a pending team slot booking.", "")]
    public Task<Guid> ConfirmAsync(Guid id, ConfirmTeamSlotBookingRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpPost("{id:guid}/cancel")]
    [MustHavePermission(FSHAction.Update, FSHResource.TeamSlotBookings)]
    [OpenApiOperation("Cancel a team slot booking and release the slot.", "")]
    public Task<Guid> CancelAsync(Guid id, CancelTeamSlotBookingRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TeamSlotBookings)]
    [OpenApiOperation("Delete a team slot booking.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteTeamSlotBookingRequest(id));
}
