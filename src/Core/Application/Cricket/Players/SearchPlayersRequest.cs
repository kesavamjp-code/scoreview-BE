using FSH.WebApi.Domain.Cricket.Players;

namespace FSH.WebApi.Application.Cricket.Players;

public class SearchPlayersRequest : PaginationFilter, IRequest<PaginationResponse<PlayerDto>>
{
    public string? PlayerName { get; set; }
    public string? City { get; set; }
    public string? PlayerRole { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchPlayersRequestSpec
    : EntitiesByPaginationFilterSpec<Player, PlayerDto>
{
    public SearchPlayersRequestSpec(SearchPlayersRequest request)
        : base(request)
    {
        Query
            .Where(p => !p.Deleted)
            .Where(p => string.IsNullOrEmpty(request.PlayerName)
                || p.PlayerName.Contains(request.PlayerName))
            .Where(p => string.IsNullOrEmpty(request.City)
                || p.City == request.City)
            .Where(p => string.IsNullOrEmpty(request.PlayerRole)
                || p.PlayerRole == request.PlayerRole)
            .Where(p => !request.IsActive.HasValue
                || p.IsActive == request.IsActive.Value)
            .OrderBy(p => p.PlayerName);
    }
}

public class SearchPlayersRequestHandler
    : IRequestHandler<SearchPlayersRequest, PaginationResponse<PlayerDto>>
{
    private readonly IReadRepository<Player> _repository;

    public SearchPlayersRequestHandler(IReadRepository<Player> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<PlayerDto>> Handle(
        SearchPlayersRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchPlayersRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}