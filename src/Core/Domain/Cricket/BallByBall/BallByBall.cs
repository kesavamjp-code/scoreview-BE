
using FSH.WebApi.Domain.Cricket.Matches;

namespace FSH.WebApi.Domain.Cricket.BallByBall;

public class BallByBall : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }

    public int InningsNumber { get; private set; }

    public int OverNumber { get; private set; }

    public int BallNumber { get; private set; }

    public Guid? BatsmanId { get; private set; }

    public Guid? BowlerId { get; private set; }

    public int RunsScored { get; private set; }

    public int ExtraRuns { get; private set; }

    public string? ExtraType { get; private set; }

    public bool IsWicket { get; private set; }

    public string? WicketType { get; private set; }

    public Guid? DismissedPlayerId { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool Deleted { get; set; }

    private BallByBall()
    {
    }

    public BallByBall(
        Guid matchId,
        int inningsNumber,
        int overNumber,
        int ballNumber,
        Guid? batsmanId,
        Guid? bowlerId,
        int runsScored,
        int extraRuns,
        string? extraType,
        bool isWicket,
        string? wicketType,
        Guid? dismissedPlayerId)
    {
        MatchId = matchId;
        InningsNumber = inningsNumber;
        OverNumber = overNumber;
        BallNumber = ballNumber;
        BatsmanId = batsmanId;
        BowlerId = bowlerId;
        RunsScored = runsScored;
        ExtraRuns = extraRuns;
        ExtraType = extraType;
        IsWicket = isWicket;
        WicketType = wicketType;
        DismissedPlayerId = dismissedPlayerId;
        IsActive = true;
    }

    public BallByBall Update(
        int inningsNumber,
        int overNumber,
        int ballNumber,
        Guid? batsmanId,
        Guid? bowlerId,
        int runsScored,
        int extraRuns,
        string? extraType,
        bool isWicket,
        string? wicketType,
        Guid? dismissedPlayerId)
    {
        InningsNumber = inningsNumber;
        OverNumber = overNumber;
        BallNumber = ballNumber;
        BatsmanId = batsmanId;
        BowlerId = bowlerId;
        RunsScored = runsScored;
        ExtraRuns = extraRuns;
        ExtraType = extraType;
        IsWicket = isWicket;
        WicketType = wicketType;
        DismissedPlayerId = dismissedPlayerId;

        return this;
    }

    public BallByBall ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
