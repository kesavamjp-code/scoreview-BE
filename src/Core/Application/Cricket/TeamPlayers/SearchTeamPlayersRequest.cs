using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.TeamPlayers;
using FSH.WebApi.Domain.Cricket.Teams;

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
    private readonly IReadRepository<Team> _teamRepository;
    private readonly IReadRepository<Player> _playerRepository;

    public SearchTeamPlayersRequestHandler(
        IReadRepository<TeamPlayer> repository,
        IReadRepository<Team> teamRepository,
        IReadRepository<Player> playerRepository)
    {
        _repository = repository;
        _teamRepository = teamRepository;
        _playerRepository = playerRepository;
    }

    public async Task<PaginationResponse<TeamPlayerDto>> Handle(
        SearchTeamPlayersRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new SearchTeamPlayersRequestSpec(request);

        var response = await _repository.PaginatedListAsync(
            spec,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        if (response.Data.Count > 0)
        {
            var teams = (await _teamRepository.ListAsync(cancellationToken))
                .Where(t => !t.Deleted)
                .ToDictionary(t => t.Id, t => t.Name);
            var players = (await _playerRepository.ListAsync(cancellationToken))
                .Where(p => !p.Deleted)
                .ToDictionary(p => p.Id);

            foreach (var dto in response.Data)
            {
                if (teams.TryGetValue(dto.TeamId, out var teamName))
                {
                    dto.TeamName = teamName;
                }

                if (players.TryGetValue(dto.PlayerId, out var player))
                {
                    dto.PlayerName = player.PlayerName;
                    dto.PlayerShortName = player.ShortName;
                    dto.PlayerProfileImage = player.ProfileImage;
                }
            }
        }

        return response;
    }
}