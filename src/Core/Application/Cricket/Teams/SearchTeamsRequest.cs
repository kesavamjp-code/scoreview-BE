
using FSH.WebApi.Domain.Cricket.Teams;

namespace FSH.WebApi.Application.Cricket.Teams;

public class SearchTeamsRequest
    : PaginationFilter,
      IRequest<PaginationResponse<TeamDto>>
{
}

public class TeamsBySearchRequestSpec
    : EntitiesByPaginationFilterSpec<Team, TeamDto>
{
    public TeamsBySearchRequestSpec(SearchTeamsRequest request)
        : base(request)
    {
        Query
            .Where(t => !t.Deleted)
            .OrderBy(t => t.Name, !request.HasOrderBy());
    }
}

public class SearchTeamsRequestHandler
    : IRequestHandler<SearchTeamsRequest, PaginationResponse<TeamDto>>
{
    private readonly IReadRepository<Team> _repository;

    public SearchTeamsRequestHandler(IReadRepository<Team> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<TeamDto>> Handle(
        SearchTeamsRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new TeamsBySearchRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
