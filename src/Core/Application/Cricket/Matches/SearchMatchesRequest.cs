using FSH.WebApi.Domain.Cricket.Matches;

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

    public SearchMatchesRequestHandler(IReadRepository<Match> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<MatchDto>> Handle(
        SearchMatchesRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchMatchesRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}