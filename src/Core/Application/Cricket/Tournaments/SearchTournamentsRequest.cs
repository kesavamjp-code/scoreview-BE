using FSH.WebApi.Domain.Cricket.Tournament;

namespace FSH.WebApi.Application.Cricket.Tournaments;

public class SearchTournamentsRequest
    : PaginationFilter,
      IRequest<PaginationResponse<TournamentDto>>
{
}

public class TournamentsBySearchRequestSpec
    : EntitiesByPaginationFilterSpec<Tournament, TournamentDto>
{
    public TournamentsBySearchRequestSpec(
        SearchTournamentsRequest request)
        : base(request)
    {
        Query
            .Where(t => !t.Deleted)
            .OrderBy(t => t.Name, !request.HasOrderBy());
    }
}

public class SearchTournamentsRequestHandler
    : IRequestHandler<SearchTournamentsRequest,
        PaginationResponse<TournamentDto>>
{
    private readonly IReadRepository<Tournament> _repository;

    public SearchTournamentsRequestHandler(
        IReadRepository<Tournament> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<TournamentDto>> Handle(
        SearchTournamentsRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new TournamentsBySearchRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
