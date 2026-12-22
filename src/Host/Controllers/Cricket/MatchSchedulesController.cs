using FSH.WebApi.Application.Cricket.MatchSchedules;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class MatchSchedulesController : VersionedApiController
{
    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.MatchSchedules)]
    [OpenApiOperation("Search match schedules.", "")]
    public Task<PaginationResponse<MatchScheduleDto>> SearchAsync(SearchMatchSchedulesRequest request) =>
        Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.MatchSchedules)]
    [OpenApiOperation("Get match schedule details.", "")]
    public Task<MatchScheduleDto> GetAsync(Guid id) =>
        Mediator.Send(new GetMatchScheduleRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.MatchSchedules)]
    [OpenApiOperation("Create a match schedule.", "")]
    public Task<Guid> CreateAsync(CreateMatchScheduleRequest request) =>
        Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchSchedules)]
    [OpenApiOperation("Update a match schedule.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateMatchScheduleRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpPost("{id:guid}/reschedule")]
    [MustHavePermission(FSHAction.Update, FSHResource.MatchSchedules)]
    [OpenApiOperation("Reschedule a match.", "")]
    public Task<Guid> RescheduleAsync(Guid id, RescheduleMatchRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.MatchSchedules)]
    [OpenApiOperation("Delete a match schedule.", "")]
    public Task<Guid> DeleteAsync(Guid id) =>
        Mediator.Send(new DeleteMatchScheduleRequest(id));
}
