
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;

namespace FSH.WebApi.Application.Cricket.MatchInnings;

public class SearchMatchInningsRequest : PaginationFilter, IRequest<PaginationResponse<MatchInningsDto>>
{
    public Guid? MatchId { get; set; }

    public int? InningsNumber { get; set; }

    public Guid? BattingTeamId { get; set; }

    public Guid? BowlingTeamId { get; set; }

    public bool? IsCompleted { get; set; }

    public bool? IsActive { get; set; }
}

public class SearchMatchInningsRequestSpec
    : EntitiesByPaginationFilterSpec<MatchInningsEntity, MatchInningsDto>
{
    public SearchMatchInningsRequestSpec(SearchMatchInningsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.InningsNumber == request.InningsNumber, request.InningsNumber.HasValue)
            .Where(x => x.BattingTeamId == request.BattingTeamId, request.BattingTeamId.HasValue)
            .Where(x => x.BowlingTeamId == request.BowlingTeamId, request.BowlingTeamId.HasValue)
            .Where(x => x.IsCompleted == request.IsCompleted, request.IsCompleted.HasValue)
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.MatchId)
            .ThenBy(x => x.InningsNumber);
    }
}

public class SearchMatchInningsRequestHandler
    : IRequestHandler<SearchMatchInningsRequest, PaginationResponse<MatchInningsDto>>
{
    private readonly IReadRepository<MatchInningsEntity> _repository;

    public SearchMatchInningsRequestHandler(IReadRepository<MatchInningsEntity> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<MatchInningsDto>> Handle(
        SearchMatchInningsRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchMatchInningsRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
