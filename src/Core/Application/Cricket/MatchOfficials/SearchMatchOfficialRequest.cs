using MatchOfficialEntity = FSH.WebApi.Domain.Cricket.MatchOfficials.MatchOfficial;

namespace FSH.WebApi.Application.Cricket.MatchOfficials;

public class SearchMatchOfficialRequest : PaginationFilter, IRequest<PaginationResponse<MatchOfficialDto>>
{
    public Guid? MatchId { get; set; }
    public string? OfficialName { get; set; }
    public string? OfficialRole { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchMatchOfficialRequestHandler
    : IRequestHandler<SearchMatchOfficialRequest, PaginationResponse<MatchOfficialDto>>
{
    private readonly IReadRepository<MatchOfficialEntity> _repository;

    public SearchMatchOfficialRequestHandler(IReadRepository<MatchOfficialEntity> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<MatchOfficialDto>> Handle(
        SearchMatchOfficialRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchMatchOfficialSpecification(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}

public class SearchMatchOfficialSpecification
    : EntitiesByPaginationFilterSpec<MatchOfficialEntity, MatchOfficialDto>
{
    public SearchMatchOfficialSpecification(SearchMatchOfficialRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => request.MatchId == null || x.MatchId == request.MatchId)
            .Where(x => string.IsNullOrEmpty(request.OfficialName) || x.OfficialName.Contains(request.OfficialName))
            .Where(x => string.IsNullOrEmpty(request.OfficialRole) || x.OfficialRole == request.OfficialRole)
            .Where(x => request.IsActive == null || x.IsActive == request.IsActive)
            .OrderBy(x => x.OfficialName);
    }
}