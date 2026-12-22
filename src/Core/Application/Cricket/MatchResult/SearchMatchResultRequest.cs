using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;

namespace FSH.WebApi.Application.Cricket.MatchResult;

public class SearchMatchResultRequest : PaginationFilter, IRequest<PaginationResponse<MatchResultDto>>
{
    public Guid? MatchId { get; set; }
    public Guid? WinnerTeamId { get; set; }
    public string? ResultType { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchMatchResultRequestHandler
    : IRequestHandler<SearchMatchResultRequest, PaginationResponse<MatchResultDto>>
{
    private readonly IReadRepository<MatchResultEntity> _repository;

    public SearchMatchResultRequestHandler(IReadRepository<MatchResultEntity> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<MatchResultDto>> Handle(
        SearchMatchResultRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchMatchResultSpecification(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}

public class SearchMatchResultSpecification
    : EntitiesByPaginationFilterSpec<MatchResultEntity, MatchResultDto>
{
    public SearchMatchResultSpecification(SearchMatchResultRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => request.MatchId == null || x.MatchId == request.MatchId)
            .Where(x => request.WinnerTeamId == null || x.WinnerTeamId == request.WinnerTeamId)
            .Where(x => string.IsNullOrEmpty(request.ResultType) || x.ResultType == request.ResultType)
            .Where(x => request.IsActive == null || x.IsActive == request.IsActive)
            .OrderByDescending(x => x.CreatedOn);
    }
}