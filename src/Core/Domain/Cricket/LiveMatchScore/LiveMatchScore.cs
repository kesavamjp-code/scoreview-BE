namespace FSH.WebApi.Domain.Cricket.LiveMatchScore;

public class LiveMatchScore : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public int CurrentInningsNumber { get; private set; } = 1;
    public Guid? BattingTeamId { get; private set; }
    public Guid? BowlingTeamId { get; private set; }
    public int TotalRuns { get; private set; }
    public int TotalWickets { get; private set; }
    public decimal TotalOvers { get; private set; }
    public int CurrentOverNumber { get; private set; }
    public int CurrentBallNumber { get; private set; }
    public int? TargetRuns { get; private set; }
    public int? RequiredRuns { get; private set; }
    public int? RemainingBalls { get; private set; }
    public decimal CurrentRunRate { get; private set; }
    public decimal RequiredRunRate { get; private set; }
    public Guid? StrikerPlayerId { get; private set; }
    public Guid? NonStrikerPlayerId { get; private set; }
    public Guid? CurrentBowlerId { get; private set; }
    public string? LastBallSummary { get; private set; }
    public string? RecentBallsJson { get; private set; }
    public int ExtrasTotal { get; private set; }
    public string MatchStatus { get; private set; } = "Scheduled";
    public DateTime LastUpdatedOn { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private LiveMatchScore()
    {
    }

    public LiveMatchScore(Guid matchId)
    {
        MatchId = matchId;
        CurrentInningsNumber = 1;
        MatchStatus = "Scheduled";
        LastUpdatedOn = DateTime.UtcNow;
        IsActive = true;
    }

    public LiveMatchScore UpdateSnapshot(
        int currentInningsNumber,
        Guid? battingTeamId,
        Guid? bowlingTeamId,
        int totalRuns,
        int totalWickets,
        decimal totalOvers,
        int currentOverNumber,
        int currentBallNumber,
        int? targetRuns,
        int? requiredRuns,
        int? remainingBalls,
        decimal currentRunRate,
        decimal requiredRunRate,
        Guid? strikerPlayerId,
        Guid? nonStrikerPlayerId,
        Guid? currentBowlerId,
        string? lastBallSummary,
        string? recentBallsJson,
        int extrasTotal,
        string matchStatus)
    {
        CurrentInningsNumber = currentInningsNumber;
        BattingTeamId = battingTeamId;
        BowlingTeamId = bowlingTeamId;
        TotalRuns = totalRuns;
        TotalWickets = totalWickets;
        TotalOvers = totalOvers;
        CurrentOverNumber = currentOverNumber;
        CurrentBallNumber = currentBallNumber;
        TargetRuns = targetRuns;
        RequiredRuns = requiredRuns;
        RemainingBalls = remainingBalls;
        CurrentRunRate = currentRunRate;
        RequiredRunRate = requiredRunRate;
        StrikerPlayerId = strikerPlayerId;
        NonStrikerPlayerId = nonStrikerPlayerId;
        CurrentBowlerId = currentBowlerId;
        LastBallSummary = lastBallSummary;
        RecentBallsJson = recentBallsJson;
        ExtrasTotal = extrasTotal;
        MatchStatus = matchStatus;
        LastUpdatedOn = DateTime.UtcNow;
        return this;
    }

    public LiveMatchScore ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}

