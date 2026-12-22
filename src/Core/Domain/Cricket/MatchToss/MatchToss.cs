namespace FSH.WebApi.Domain.Cricket.MatchToss;

public class MatchToss : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public Guid TossWinnerTeamId { get; private set; }
    public string TossDecision { get; private set; } = "Bat";
    public Guid? BattingFirstTeamId { get; private set; }
    public Guid? BowlingFirstTeamId { get; private set; }
    public Guid? TossCalledByTeamId { get; private set; }
    public string? TossCall { get; private set; }
    public DateTime? TossTime { get; private set; }
    public string? TossNotes { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private MatchToss()
    {
    }

    public MatchToss(
        Guid matchId,
        Guid tossWinnerTeamId,
        string tossDecision,
        Guid? battingFirstTeamId,
        Guid? bowlingFirstTeamId,
        Guid? tossCalledByTeamId,
        string? tossCall,
        DateTime? tossTime,
        string? tossNotes)
    {
        MatchId = matchId;
        TossWinnerTeamId = tossWinnerTeamId;
        TossDecision = string.IsNullOrWhiteSpace(tossDecision) ? "Bat" : tossDecision;
        BattingFirstTeamId = battingFirstTeamId;
        BowlingFirstTeamId = bowlingFirstTeamId;
        TossCalledByTeamId = tossCalledByTeamId;
        TossCall = tossCall;
        TossTime = tossTime ?? DateTime.UtcNow;
        TossNotes = tossNotes;
        IsActive = true;
    }

    public MatchToss Update(
        Guid tossWinnerTeamId,
        string tossDecision,
        Guid? battingFirstTeamId,
        Guid? bowlingFirstTeamId,
        Guid? tossCalledByTeamId,
        string? tossCall,
        DateTime? tossTime,
        string? tossNotes)
    {
        TossWinnerTeamId = tossWinnerTeamId;
        TossDecision = string.IsNullOrWhiteSpace(tossDecision) ? TossDecision : tossDecision;
        BattingFirstTeamId = battingFirstTeamId;
        BowlingFirstTeamId = bowlingFirstTeamId;
        TossCalledByTeamId = tossCalledByTeamId;
        TossCall = tossCall;
        TossTime = tossTime ?? TossTime;
        TossNotes = tossNotes;
        return this;
    }

    public MatchToss ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
