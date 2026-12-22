
using FSH.WebApi.Domain.Cricket.TournamentTeams;

namespace FSH.WebApi.Application.Cricket.TournamentTeams;

public class SearchTournamentTeamsRequest : PaginationFilter, IRequest<PaginationResponse<TournamentTeamDto>>
{
    public Guid? TournamentId { get; set; }

    public Guid? TeamId { get; set; }
}

public class TournamentTeamsBySearchRequestSpec : EntitiesByPaginationFilterSpec<TournamentTeam, TournamentTeamDto>
{
    public TournamentTeamsBySearchRequestSpec(SearchTournamentTeamsRequest request)
        : base(request)
    {
        Query
            .Where(t => !t.Deleted)
            .Include(t => t.Team);

        if (request.TournamentId.HasValue)
        {
            Query.Where(t => t.TournamentId == request.TournamentId.Value);
        }

        if (request.TeamId.HasValue)
        {
            Query.Where(t => t.TeamId == request.TeamId.Value);
        }

        Query.OrderBy(t => t.Team!.Name);
    }
}

public class SearchTournamentTeamsRequestHandler
    : IRequestHandler<SearchTournamentTeamsRequest, PaginationResponse<TournamentTeamDto>>
{
    private readonly IReadRepository<TournamentTeam> _repository;

    public SearchTournamentTeamsRequestHandler(IReadRepository<TournamentTeam> repository)
    {
        _repository = repository;
    }

    public Task<PaginationResponse<TournamentTeamDto>> Handle(
        SearchTournamentTeamsRequest request,
        CancellationToken cancellationToken)
    {
        return _repository.PaginatedListAsync(
            new TournamentTeamsBySearchRequestSpec(request),
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
