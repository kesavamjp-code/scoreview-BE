
using FSH.WebApi.Domain.Cricket.Matches;

namespace FSH.WebApi.Domain.Cricket.MatchPlayingXI;

public class MatchPlayingXI : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid PlayerId { get; private set; }

    public int BattingOrder { get; private set; }

    public bool IsCaptain { get; private set; }
    public bool IsWicketKeeper { get; private set; }
    public bool IsSubstitute { get; private set; }

    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private MatchPlayingXI()
    {
    }

    public MatchPlayingXI(
        Guid matchId,
        Guid teamId,
        Guid playerId,
        int battingOrder,
        bool isCaptain,
        bool isWicketKeeper,
        bool isSubstitute)
    {
        MatchId = matchId;
        TeamId = teamId;
        PlayerId = playerId;
        BattingOrder = battingOrder;
        IsCaptain = isCaptain;
        IsWicketKeeper = isWicketKeeper;
        IsSubstitute = isSubstitute;
        IsActive = true;
    }

    public MatchPlayingXI Update(
        int battingOrder,
        bool isCaptain,
        bool isWicketKeeper,
        bool isSubstitute)
    {
        BattingOrder = battingOrder;
        IsCaptain = isCaptain;
        IsWicketKeeper = isWicketKeeper;
        IsSubstitute = isSubstitute;

        return this;
    }

    public MatchPlayingXI ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
