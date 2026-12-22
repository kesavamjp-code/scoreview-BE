
namespace FSH.WebApi.Domain.Cricket.MatchInnings;

public class MatchInnings : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }

    public int InningsNumber { get; private set; }

    public Guid BattingTeamId { get; private set; }

    public Guid BowlingTeamId { get; private set; }

    public int TotalRuns { get; private set; }

    public int TotalWickets { get; private set; }

    public decimal TotalOvers { get; private set; }

    public bool IsCompleted { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool Deleted { get; set; }

    public MatchInnings(
        Guid matchId,
        int inningsNumber,
        Guid battingTeamId,
        Guid bowlingTeamId,
        int totalRuns,
        int totalWickets,
        decimal totalOvers,
        bool isCompleted)
    {
        MatchId = matchId;
        InningsNumber = inningsNumber;
        BattingTeamId = battingTeamId;
        BowlingTeamId = bowlingTeamId;
        TotalRuns = totalRuns;
        TotalWickets = totalWickets;
        TotalOvers = totalOvers;
        IsCompleted = isCompleted;
    }

    public MatchInnings Update(
        int inningsNumber,
        Guid battingTeamId,
        Guid bowlingTeamId,
        int totalRuns,
        int totalWickets,
        decimal totalOvers,
        bool isCompleted)
    {
        InningsNumber = inningsNumber;
        BattingTeamId = battingTeamId;
        BowlingTeamId = bowlingTeamId;
        TotalRuns = totalRuns;
        TotalWickets = totalWickets;
        TotalOvers = totalOvers;
        IsCompleted = isCompleted;

        return this;
    }

    public MatchInnings ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
