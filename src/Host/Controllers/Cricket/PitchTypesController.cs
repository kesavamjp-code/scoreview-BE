using FSH.WebApi.Application.Cricket.Masters;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class PitchTypesController : VersionedApiController
{
    [HttpGet]
    [MustHavePermission(FSHAction.View, FSHResource.PitchTypes)]
    [OpenApiOperation("Get all active pitch types.", "")]
    public Task<List<PitchTypeDto>> GetAllAsync() => Mediator.Send(new GetAllPitchTypesRequest());

    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.PitchTypes)]
    [OpenApiOperation("Search pitch types.", "")]
    public Task<PaginationResponse<PitchTypeDto>> SearchAsync(SearchPitchTypesRequest request) => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.PitchTypes)]
    [OpenApiOperation("Get pitch type details.", "")]
    public Task<PitchTypeDto> GetAsync(Guid id) => Mediator.Send(new GetPitchTypeRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.PitchTypes)]
    [OpenApiOperation("Create a pitch type.", "")]
    public Task<Guid> CreateAsync(CreatePitchTypeRequest request) => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.PitchTypes)]
    [OpenApiOperation("Update a pitch type.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdatePitchTypeRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.PitchTypes)]
    [OpenApiOperation("Delete a pitch type.", "")]
    public Task<Guid> DeleteAsync(Guid id) => Mediator.Send(new DeletePitchTypeRequest(id));
}
