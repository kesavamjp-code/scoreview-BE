using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.TeamPlayers;

namespace FSH.WebApi.Application.Cricket.TeamPlayers;

public class UpdateTeamPlayerRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public Guid TeamId { get; set; }

    public Guid PlayerId { get; set; }

    public int JerseyNumber { get; set; }

    public bool IsCaptain { get; set; }

    public bool IsWicketKeeper { get; set; }
}

public class UpdateTeamPlayerRequestValidator
    : CustomValidator<UpdateTeamPlayerRequest>
{
    public UpdateTeamPlayerRequestValidator()
    {
        RuleFor(p => p.Id).NotEmpty();
        RuleFor(p => p.TeamId).NotEmpty();
        RuleFor(p => p.PlayerId).NotEmpty();

        RuleFor(p => p.JerseyNumber)
            .GreaterThan(0)
            .LessThanOrEqualTo(999);
    }
}

public class UpdateTeamPlayerRequestHandler
    : IRequestHandler<UpdateTeamPlayerRequest, Guid>
{
    private readonly IRepository<Team> _teamRepository;
    private readonly IRepository<Player> _playerRepository;
    private readonly IRepository<TeamPlayer> _teamPlayerRepository;
    private readonly IRepositoryWithEvents<TeamPlayer> _repository;

    public UpdateTeamPlayerRequestHandler(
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
        UpdateTeamPlayerRequest request,
        CancellationToken cancellationToken)
    {
        var registration = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (registration == null || registration.Deleted)
        {
            throw new NotFoundException("Team player registration not found.");
        }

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

        if (existing != null && existing.Id != request.Id)
        {
            throw new ConflictException(
                "This player is already registered in this team.");
        }

        registration.Update(
            request.TeamId,
            request.PlayerId,
            request.JerseyNumber,
            request.IsCaptain,
            request.IsWicketKeeper);

        await _repository.UpdateAsync(registration, cancellationToken);

        return registration.Id;
    }
}