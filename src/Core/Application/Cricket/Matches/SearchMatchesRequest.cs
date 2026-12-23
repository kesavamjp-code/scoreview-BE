using FSH.WebApi.Domain.Cricket.Masters;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;

namespace FSH.WebApi.Application.Cricket.Matches;

public class SearchMatchesRequest
    : PaginationFilter, IRequest<PaginationResponse<MatchDto>>
{
    public Guid? TournamentId { get; set; }

    public Guid? TournamentGroupId { get; set; }

    public Guid? TournamentRoundId { get; set; }

    public Guid? GroundId { get; set; }

    public Guid? TeamId { get; set; }

    public DateTime? MatchDate { get; set; }

    public string? MatchStatus { get; set; }

    public bool? IsActive { get; set; }
}

public class SearchMatchesRequestSpec
    : EntitiesByPaginationFilterSpec<Match, MatchDto>
{
    public SearchMatchesRequestSpec(SearchMatchesRequest request)
        : base(request)
    {
        Query
            .Where(m => !m.Deleted)
            .Where(m => !request.TournamentId.HasValue
                || m.TournamentId == request.TournamentId.Value)
            .Where(m => !request.TournamentGroupId.HasValue
                || m.TournamentGroupId == request.TournamentGroupId.Value)
            .Where(m => !request.TournamentRoundId.HasValue
                || m.TournamentRoundId == request.TournamentRoundId.Value)
            .Where(m => !request.GroundId.HasValue
                || m.GroundId == request.GroundId.Value)
            .Where(m => !request.TeamId.HasValue
                || m.TeamAId == request.TeamId.Value
                || m.TeamBId == request.TeamId.Value)
            .Where(m => !request.MatchDate.HasValue
                || m.MatchDate.Date == request.MatchDate.Value.Date)
            .Where(m => string.IsNullOrEmpty(request.MatchStatus)
                || m.MatchStatus == request.MatchStatus)
            .Where(m => !request.IsActive.HasValue
                || m.IsActive == request.IsActive.Value)
            .OrderBy(m => m.MatchDate)
            .ThenBy(m => m.MatchNumber);
    }
}

public class SearchMatchesRequestHandler
    : IRequestHandler<SearchMatchesRequest, PaginationResponse<MatchDto>>
{
    private readonly IReadRepository<Match> _repository;
    private readonly IReadRepository<Tournament> _tournamentRepository;
    private readonly IReadRepository<Team> _teamRepository;
    private readonly IReadRepository<Ground> _groundRepository;

    public SearchMatchesRequestHandler(
        IReadRepository<Match> repository,
        IReadRepository<Tournament> tournamentRepository,
        IReadRepository<Team> teamRepository,
        IReadRepository<Ground> groundRepository)
    {
        _repository = repository;
        _tournamentRepository = tournamentRepository;
        _teamRepository = teamRepository;
        _groundRepository = groundRepository;
    }

    public async Task<PaginationResponse<MatchDto>> Handle(
        SearchMatchesRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchMatchesRequestSpec(request);

        var response = await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        if (response.Data.Count > 0)
        {
            var tournaments = (await _tournamentRepository.ListAsync(cancellationToken))
                .Where(t => !t.Deleted)
                .ToDictionary(t => t.Id, t => t.Name);
            var teams = (await _teamRepository.ListAsync(cancellationToken))
                .Where(t => !t.Deleted)
                .ToDictionary(t => t.Id, t => t.Name);
            var grounds = (await _groundRepository.ListAsync(cancellationToken))
                .Where(g => !g.Deleted)
                .ToDictionary(g => g.Id, g => g.Name);

            foreach (var dto in response.Data)
            {
                dto.TournamentName = tournaments.TryGetValue(dto.TournamentId, out var tn) ? tn : string.Empty;
                dto.TeamAName = teams.TryGetValue(dto.TeamAId, out var ta) ? ta : string.Empty;
                dto.TeamBName = teams.TryGetValue(dto.TeamBId, out var tb) ? tb : string.Empty;
                dto.GroundName = grounds.TryGetValue(dto.GroundId, out var gn) ? gn : string.Empty;
            }
        }

        return response;
    }
}