
using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;

namespace FSH.WebApi.Application.Cricket.MatchPlayingXI;

public class SearchMatchPlayingXIRequest
    : PaginationFilter, IRequest<PaginationResponse<MatchPlayingXIDto>>
{
    public Guid? MatchId { get; set; }
    public Guid? TeamId { get; set; }
    public Guid? PlayerId { get; set; }

    public bool? IsCaptain { get; set; }
    public bool? IsWicketKeeper { get; set; }
    public bool? IsSubstitute { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchMatchPlayingXIRequestSpec
    : EntitiesByPaginationFilterSpec<MatchPlayingXIEntity, MatchPlayingXIDto>
{
    public SearchMatchPlayingXIRequestSpec(SearchMatchPlayingXIRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => !request.MatchId.HasValue
                || x.MatchId == request.MatchId.Value)
            .Where(x => !request.TeamId.HasValue
                || x.TeamId == request.TeamId.Value)
            .Where(x => !request.PlayerId.HasValue
                || x.PlayerId == request.PlayerId.Value)
            .Where(x => !request.IsCaptain.HasValue
                || x.IsCaptain == request.IsCaptain.Value)
            .Where(x => !request.IsWicketKeeper.HasValue
                || x.IsWicketKeeper == request.IsWicketKeeper.Value)
            .Where(x => !request.IsSubstitute.HasValue
                || x.IsSubstitute == request.IsSubstitute.Value)
            .Where(x => !request.IsActive.HasValue
                || x.IsActive == request.IsActive.Value)
            .OrderBy(x => x.BattingOrder);
    }
}

public class SearchMatchPlayingXIRequestHandler
    : IRequestHandler<SearchMatchPlayingXIRequest, PaginationResponse<MatchPlayingXIDto>>
{
    private readonly IReadRepository<MatchPlayingXIEntity> _repository;

    public SearchMatchPlayingXIRequestHandler(
        IReadRepository<MatchPlayingXIEntity> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<MatchPlayingXIDto>> Handle(
        SearchMatchPlayingXIRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchMatchPlayingXIRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
