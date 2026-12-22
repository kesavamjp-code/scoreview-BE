using TournamentPointsTableEntity = FSH.WebApi.Domain.Cricket.TournamentPointsTable.TournamentPointsTable;

namespace FSH.WebApi.Application.Cricket.TournamentPointsTable;

public class RecalculatePointsTableRequest : IRequest<List<GroupPointsTableDto>>
{
    public Guid TournamentId { get; set; }
    public RecalculatePointsTableRequest(Guid tournamentId) => TournamentId = tournamentId;
}

public class RecalculatePointsTableRequestHandler : IRequestHandler<RecalculatePointsTableRequest, List<GroupPointsTableDto>>
{
    private readonly IPointsTableService _service;
    public RecalculatePointsTableRequestHandler(IPointsTableService service) => _service = service;

    public Task<List<GroupPointsTableDto>> Handle(RecalculatePointsTableRequest request, CancellationToken cancellationToken) =>
        _service.RecalculateAsync(request.TournamentId, cancellationToken);
}

public class GetTournamentPointsTableRequest : IRequest<List<GroupPointsTableDto>>
{
    public Guid TournamentId { get; set; }
    public Guid? GroupId { get; set; }
    public GetTournamentPointsTableRequest(Guid tournamentId, Guid? groupId = null)
    {
        TournamentId = tournamentId;
        GroupId = groupId;
    }
}

public class GetTournamentPointsTableRequestHandler : IRequestHandler<GetTournamentPointsTableRequest, List<GroupPointsTableDto>>
{
    private readonly IPointsTableService _service;
    public GetTournamentPointsTableRequestHandler(IPointsTableService service) => _service = service;

    public Task<List<GroupPointsTableDto>> Handle(GetTournamentPointsTableRequest request, CancellationToken cancellationToken) =>
        _service.GetPointsTableAsync(request.TournamentId, request.GroupId, cancellationToken);
}

public class SearchTournamentPointsTableRequest : PaginationFilter, IRequest<PaginationResponse<TournamentPointsTableDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TeamId { get; set; }
    public bool? IsQualified { get; set; }
}

public class SearchTournamentPointsTableSpec : EntitiesByPaginationFilterSpec<TournamentPointsTableEntity, TournamentPointsTableDto>
{
    public SearchTournamentPointsTableSpec(SearchTournamentPointsTableRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TournamentGroupId == request.TournamentGroupId, request.TournamentGroupId.HasValue)
            .Where(x => x.TeamId == request.TeamId, request.TeamId.HasValue)
            .Where(x => x.IsQualified == request.IsQualified, request.IsQualified.HasValue)
            .OrderBy(x => x.Rank);
    }
}

public class SearchTournamentPointsTableRequestHandler : IRequestHandler<SearchTournamentPointsTableRequest, PaginationResponse<TournamentPointsTableDto>>
{
    private readonly IReadRepository<TournamentPointsTableEntity> _repository;
    public SearchTournamentPointsTableRequestHandler(IReadRepository<TournamentPointsTableEntity> repository) => _repository = repository;

    public Task<PaginationResponse<TournamentPointsTableDto>> Handle(SearchTournamentPointsTableRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentPointsTableSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
