using FSH.WebApi.Application.Cricket.Masters;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class CricketMastersController : VersionedApiController
{
    [HttpGet("all")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketMasters)]
    [OpenApiOperation("Get all active cricket masters in a single response for dropdowns.", "")]
    public Task<AllCricketMastersDto> GetAllAsync() => Mediator.Send(new GetAllCricketMastersRequest());

    // Cities
    [HttpGet("cities")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketMasters)]
    [OpenApiOperation("Get all cities.", "")]
    public Task<List<CityDto>> GetCitiesAsync() => Mediator.Send(new GetCitiesRequest());

    [HttpPost("cities")]
    [MustHavePermission(FSHAction.Create, FSHResource.CricketMasters)]
    [OpenApiOperation("Create a city.", "")]
    public Task<Guid> CreateCityAsync(CreateCityRequest request) => Mediator.Send(request);

    [HttpPut("cities/{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.CricketMasters)]
    [OpenApiOperation("Update a city.", "")]
    public Task<Guid> UpdateCityAsync(Guid id, UpdateCityRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("cities/{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.CricketMasters)]
    [OpenApiOperation("Delete a city.", "")]
    public Task<Guid> DeleteCityAsync(Guid id) => Mediator.Send(new DeleteCityRequest(id));

    // Extra Types
    [HttpGet("extra-types")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketMasters)]
    [OpenApiOperation("Get all extra types (Wide, No Ball, Bye, Leg Bye, Penalty).", "")]
    public Task<List<ExtraTypeDto>> GetExtraTypesAsync() => Mediator.Send(new GetExtraTypesRequest());

    [HttpPost("extra-types")]
    [MustHavePermission(FSHAction.Create, FSHResource.CricketMasters)]
    [OpenApiOperation("Create an extra type.", "")]
    public Task<Guid> CreateExtraTypeAsync(CreateExtraTypeRequest request) => Mediator.Send(request);

    [HttpPut("extra-types/{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.CricketMasters)]
    [OpenApiOperation("Update an extra type.", "")]
    public Task<Guid> UpdateExtraTypeAsync(Guid id, UpdateExtraTypeRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("extra-types/{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.CricketMasters)]
    [OpenApiOperation("Delete an extra type.", "")]
    public Task<Guid> DeleteExtraTypeAsync(Guid id) => Mediator.Send(new DeleteExtraTypeRequest(id));

    // Wicket Types
    [HttpGet("wicket-types")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketMasters)]
    [OpenApiOperation("Get all wicket types (Bowled, Caught, LBW, Run Out, Stumped, etc.).", "")]
    public Task<List<WicketTypeDto>> GetWicketTypesAsync() => Mediator.Send(new GetWicketTypesRequest());

    [HttpPost("wicket-types")]
    [MustHavePermission(FSHAction.Create, FSHResource.CricketMasters)]
    [OpenApiOperation("Create a wicket type.", "")]
    public Task<Guid> CreateWicketTypeAsync(CreateWicketTypeRequest request) => Mediator.Send(request);

    [HttpPut("wicket-types/{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.CricketMasters)]
    [OpenApiOperation("Update a wicket type.", "")]
    public Task<Guid> UpdateWicketTypeAsync(Guid id, UpdateWicketTypeRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("wicket-types/{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.CricketMasters)]
    [OpenApiOperation("Delete a wicket type.", "")]
    public Task<Guid> DeleteWicketTypeAsync(Guid id) => Mediator.Send(new DeleteWicketTypeRequest(id));

    // Generic lookup masters: player-roles, batting-styles, bowling-styles, official-roles, result-types, award-types
    [HttpGet("{masterType}")]
    [MustHavePermission(FSHAction.View, FSHResource.CricketMasters)]
    [OpenApiOperation("Get items for a lookup master (player-roles, batting-styles, bowling-styles, official-roles, result-types, award-types).", "")]
    public Task<List<MasterLookupDto>> GetLookupAsync(string masterType) =>
        Mediator.Send(new GetMasterLookupListRequest(masterType));

    [HttpPost("{masterType}")]
    [MustHavePermission(FSHAction.Create, FSHResource.CricketMasters)]
    [OpenApiOperation("Create an item in a lookup master.", "")]
    public Task<Guid> CreateLookupAsync(string masterType, CreateMasterLookupRequest request)
    {
        request.MasterType = masterType;
        return Mediator.Send(request);
    }

    [HttpPut("{masterType}/{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.CricketMasters)]
    [OpenApiOperation("Update an item in a lookup master.", "")]
    public Task<Guid> UpdateLookupAsync(string masterType, Guid id, UpdateMasterLookupRequest request)
    {
        request.MasterType = masterType;
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{masterType}/{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.CricketMasters)]
    [OpenApiOperation("Delete an item from a lookup master.", "")]
    public Task<Guid> DeleteLookupAsync(string masterType, Guid id) =>
        Mediator.Send(new DeleteMasterLookupRequest(masterType, id));
}
