
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;

namespace FSH.WebApi.Application.Cricket.BallByBall;

public class SearchBallByBallRequest : PaginationFilter, IRequest<PaginationResponse<BallByBallDto>>
{
    public Guid? MatchId { get; set; }

    public int? InningsNumber { get; set; }

    public int? OverNumber { get; set; }

    public Guid? BatsmanId { get; set; }

    public Guid? BowlerId { get; set; }

    public bool? IsWicket { get; set; }

    public bool? IsActive { get; set; }
}

public class SearchBallByBallRequestSpec
    : EntitiesByPaginationFilterSpec<BallByBallEntity, BallByBallDto>
{
    public SearchBallByBallRequestSpec(SearchBallByBallRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.InningsNumber == request.InningsNumber, request.InningsNumber.HasValue)
            .Where(x => x.OverNumber == request.OverNumber, request.OverNumber.HasValue)
            .Where(x => x.BatsmanId == request.BatsmanId, request.BatsmanId.HasValue)
            .Where(x => x.BowlerId == request.BowlerId, request.BowlerId.HasValue)
            .Where(x => x.IsWicket == request.IsWicket, request.IsWicket.HasValue)
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.InningsNumber)
            .ThenBy(x => x.OverNumber)
            .ThenBy(x => x.BallNumber);
    }
}

public class SearchBallByBallRequestHandler
    : IRequestHandler<SearchBallByBallRequest, PaginationResponse<BallByBallDto>>
{
    private readonly IReadRepository<BallByBallEntity> _repository;

    public SearchBallByBallRequestHandler(IReadRepository<BallByBallEntity> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<BallByBallDto>> Handle(
        SearchBallByBallRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchBallByBallRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
