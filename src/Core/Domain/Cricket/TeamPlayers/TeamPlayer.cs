using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;

namespace FSH.WebApi.Domain.Cricket.TeamPlayers;

public class TeamPlayer : AuditableEntity, IAggregateRoot
{
    public Guid TeamId { get; private set; }

    public Guid PlayerId { get; private set; }

    public Team? Team { get; private set; }

    public Player? Player { get; private set; }

    public int JerseyNumber { get; private set; }

    public bool IsCaptain { get; private set; }

    public bool IsWicketKeeper { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool Deleted { get; set; }

    private TeamPlayer()
    {
    }

    public TeamPlayer(
        Guid teamId,
        Guid playerId,
        int jerseyNumber,
        bool isCaptain,
        bool isWicketKeeper)
    {
        TeamId = teamId;
        PlayerId = playerId;
        JerseyNumber = jerseyNumber;
        IsCaptain = isCaptain;
        IsWicketKeeper = isWicketKeeper;
        IsActive = true;
    }

    public TeamPlayer Update(
        Guid teamId,
        Guid playerId,
        int jerseyNumber,
        bool isCaptain,
        bool isWicketKeeper)
    {
        TeamId = teamId;
        PlayerId = playerId;
        JerseyNumber = jerseyNumber;
        IsCaptain = isCaptain;
        IsWicketKeeper = isWicketKeeper;

        return this;
    }

    public TeamPlayer ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}