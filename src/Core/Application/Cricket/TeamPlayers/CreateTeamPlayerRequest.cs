using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.TeamPlayers;

namespace FSH.WebApi.Application.Cricket.TeamPlayers;

public class CreateTeamPlayerRequest : IRequest<Guid>
{
    public Guid TeamId { get; set; }

    public Guid PlayerId { get; set; }

    public int JerseyNumber { get; set; }

    public bool IsCaptain { get; set; }

    public bool IsWicketKeeper { get; set; }
}

public class CreateTeamPlayerRequestValidator
    : CustomValidator<CreateTeamPlayerRequest>
{
    public CreateTeamPlayerRequestValidator()
    {
        RuleFor(p => p.TeamId).NotEmpty();
        RuleFor(p => p.PlayerId).NotEmpty();

        RuleFor(p => p.JerseyNumber)
            .GreaterThan(0)
            .LessThanOrEqualTo(999);
    }
}

public class CreateTeamPlayerRequestHandler
    : IRequestHandler<CreateTeamPlayerRequest, Guid>
{
    private readonly IRepository<Team> _teamRepository;
    private readonly IRepository<Player> _playerRepository;
    private readonly IRepository<TeamPlayer> _teamPlayerRepository;
    private readonly IRepositoryWithEvents<TeamPlayer> _repository;

    public CreateTeamPlayerRequestHandler(
        IRepository<Team> teamRepository,
        IRepository<Player> playerRepository,
        IRepository<TeamPlayer> teamPlayerRepository,
        IRepositoryWithEvents<TeamPlayer> repository)
    {
        _teamRepository = teamRepository;
        _playerRepository = playerRepository;
        _teamPlayerRepository = teamPlayerRepository;
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateTeamPlayerRequest request,
        CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(
            request.TeamId,
            cancellationToken);

        if (team == null || team.Deleted)
        {
            throw new NotFoundException("Team not found.");
        }

        var player = await _playerRepository.GetByIdAsync(
            request.PlayerId,
            cancellationToken);

        if (player == null || player.Deleted)
        {
            throw new NotFoundException("Player not found.");
        }

        var existing = await _teamPlayerRepository.FirstOrDefaultAsync(
            new TeamPlayerByTeamAndPlayerSpec(
                request.TeamId,
                request.PlayerId),
            cancellationToken);

        if (existing != null)
        {
            throw new ConflictException(
                "This player is already registered in this team.");
        }

        var teamPlayer = new TeamPlayer(
            request.TeamId,
            request.PlayerId,
            request.JerseyNumber,
            request.IsCaptain,
            request.IsWicketKeeper);

        await _repository.AddAsync(teamPlayer, cancellationToken);

        return teamPlayer.Id;
    }
}

public class TeamPlayerByTeamAndPlayerSpec
    : Specification<TeamPlayer>, ISingleResultSpecification
{
    public TeamPlayerByTeamAndPlayerSpec(Guid teamId, Guid playerId)
    {
        Query.Where(tp =>
            tp.TeamId == teamId &&
            tp.PlayerId == playerId &&
            !tp.Deleted);
    }
}