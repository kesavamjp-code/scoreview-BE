using FSH.WebApi.Domain.Cricket.TeamPlayers;

namespace FSH.WebApi.Application.Cricket.TeamPlayers;

public class SearchTeamPlayersRequest
    : PaginationFilter, IRequest<PaginationResponse<TeamPlayerDto>>
{
    public Guid? TeamId { get; set; }

    public Guid? PlayerId { get; set; }

    public int? JerseyNumber { get; set; }

    public bool? IsCaptain { get; set; }

    public bool? IsWicketKeeper { get; set; }

    public bool? IsActive { get; set; }
}

public class SearchTeamPlayersRequestSpec
    : EntitiesByPaginationFilterSpec<TeamPlayer, TeamPlayerDto>
{
    public SearchTeamPlayersRequestSpec(SearchTeamPlayersRequest request)
        : base(request)
    {
        Query
            .Where(tp => !tp.Deleted)
            .Include(tp => tp.Team)
            .Include(tp => tp.Player)
            .Where(tp => !request.TeamId.HasValue
                || tp.TeamId == request.TeamId.Value)
            .Where(tp => !request.PlayerId.HasValue
                || tp.PlayerId == request.PlayerId.Value)
            .Where(tp => !request.JerseyNumber.HasValue
                || tp.JerseyNumber == request.JerseyNumber.Value)
            .Where(tp => !request.IsCaptain.HasValue
                || tp.IsCaptain == request.IsCaptain.Value)
            .Where(tp => !request.IsWicketKeeper.HasValue
                || tp.IsWicketKeeper == request.IsWicketKeeper.Value)
            .Where(tp => !request.IsActive.HasValue
                || tp.IsActive == request.IsActive.Value)
            .OrderBy(tp => tp.JerseyNumber);
    }
}

public class SearchTeamPlayersRequestHandler
    : IRequestHandler<SearchTeamPlayersRequest, PaginationResponse<TeamPlayerDto>>
{
    private readonly IReadRepository<TeamPlayer> _repository;

    public SearchTeamPlayersRequestHandler(IReadRepository<TeamPlayer> repository)
    {
        _repository = repository;
    }

    public async Task<PaginationResponse<TeamPlayerDto>> Handle(
        SearchTeamPlayersRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchTeamPlayersRequestSpec(request);

        return await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}