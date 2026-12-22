using FSH.WebApi.Application.Cricket.Masters;

namespace FSH.WebApi.Host.Controllers.Cricket;

public class TournamentCategoriesController : VersionedApiController
{
    [HttpGet]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentCategories)]
    [OpenApiOperation("Get all active tournament categories.", "")]
    public Task<List<TournamentCategoryDto>> GetAllAsync() => Mediator.Send(new GetAllTournamentCategoriesRequest());

    [HttpPost("search")]
    [MustHavePermission(FSHAction.Search, FSHResource.TournamentCategories)]
    [OpenApiOperation("Search tournament categories.", "")]
    public Task<PaginationResponse<TournamentCategoryDto>> SearchAsync(SearchTournamentCategoriesRequest request) => Mediator.Send(request);

    [HttpGet("{id:guid}")]
    [MustHavePermission(FSHAction.View, FSHResource.TournamentCategories)]
    [OpenApiOperation("Get tournament category details.", "")]
    public Task<TournamentCategoryDto> GetAsync(Guid id) => Mediator.Send(new GetTournamentCategoryRequest(id));

    [HttpPost]
    [MustHavePermission(FSHAction.Create, FSHResource.TournamentCategories)]
    [OpenApiOperation("Create a tournament category.", "")]
    public Task<Guid> CreateAsync(CreateTournamentCategoryRequest request) => Mediator.Send(request);

    [HttpPut("{id:guid}")]
    [MustHavePermission(FSHAction.Update, FSHResource.TournamentCategories)]
    [OpenApiOperation("Update a tournament category.", "")]
    public Task<Guid> UpdateAsync(Guid id, UpdateTournamentCategoryRequest request)
    {
        request.Id = id;
        return Mediator.Send(request);
    }

    [HttpDelete("{id:guid}")]
    [MustHavePermission(FSHAction.Delete, FSHResource.TournamentCategories)]
    [OpenApiOperation("Delete a tournament category.", "")]
    public Task<Guid> DeleteAsync(Guid id) => Mediator.Send(new DeleteTournamentCategoryRequest(id));
}
