namespace FSH.WebApi.Domain.Cricket.Rankings;

public class RankingPointsConfig : AuditableEntity, IAggregateRoot
{
    public Guid? TournamentId { get; private set; }
    public string Format { get; private set; } = "Overall";

    // Batting points
    public decimal PointsPerRun { get; private set; } = 1m;
    public decimal PointsPerFour { get; private set; } = 1m;
    public decimal PointsPerSix { get; private set; } = 2m;
    public decimal ThirtyRunBonus { get; private set; } = 4m;
    public decimal FiftyRunBonus { get; private set; } = 8m;
    public decimal HundredRunBonus { get; private set; } = 16m;
    public decimal DuckPenalty { get; private set; } = -2m;
    public decimal StrikeRateBonusHigh { get; private set; } = 4m;
    public decimal StrikeRateHighThreshold { get; private set; } = 150m;
    public decimal StrikeRatePenaltyLow { get; private set; } = -2m;
    public decimal StrikeRateLowThreshold { get; private set; } = 80m;
    public int MinBallsForStrikeRate { get; private set; } = 10;

    // Bowling points
    public decimal PointsPerWicket { get; private set; } = 25m;
    public decimal PointsPerMaidenOver { get; private set; } = 8m;
    public decimal ThreeWicketBonus { get; private set; } = 4m;
    public decimal FourWicketBonus { get; private set; } = 8m;
    public decimal FiveWicketBonus { get; private set; } = 16m;
    public decimal EconomyBonusGood { get; private set; } = 4m;
    public decimal EconomyGoodThreshold { get; private set; } = 6m;
    public decimal EconomyPenaltyHigh { get; private set; } = -2m;
    public decimal EconomyHighThreshold { get; private set; } = 10m;
    public decimal MinOversForEconomy { get; private set; } = 2m;

    // Fielding points
    public decimal PointsPerCatch { get; private set; } = 8m;
    public decimal PointsPerRunOut { get; private set; } = 12m;
    public decimal PointsPerStumping { get; private set; } = 12m;

    // Team ranking points
    public decimal TeamPointsForWin { get; private set; } = 10m;
    public decimal TeamPointsForLoss { get; private set; }
    public decimal TeamPointsForTie { get; private set; } = 5m;
    public decimal TeamPointsForNoResult { get; private set; } = 3m;
    public decimal FormatMultiplier { get; private set; } = 1m;

    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private RankingPointsConfig()
    {
    }

    public RankingPointsConfig(
        Guid? tournamentId,
        string format,
        decimal pointsPerRun = 1m,
        decimal pointsPerFour = 1m,
        decimal pointsPerSix = 2m,
        decimal thirtyRunBonus = 4m,
        decimal fiftyRunBonus = 8m,
        decimal hundredRunBonus = 16m,
        decimal duckPenalty = -2m,
        decimal strikeRateBonusHigh = 4m,
        decimal strikeRateHighThreshold = 150m,
        decimal strikeRatePenaltyLow = -2m,
        decimal strikeRateLowThreshold = 80m,
        int minBallsForStrikeRate = 10,
        decimal pointsPerWicket = 25m,
        decimal pointsPerMaidenOver = 8m,
        decimal threeWicketBonus = 4m,
        decimal fourWicketBonus = 8m,
        decimal fiveWicketBonus = 16m,
        decimal economyBonusGood = 4m,
        decimal economyGoodThreshold = 6m,
        decimal economyPenaltyHigh = -2m,
        decimal economyHighThreshold = 10m,
        decimal minOversForEconomy = 2m,
        decimal pointsPerCatch = 8m,
        decimal pointsPerRunOut = 12m,
        decimal pointsPerStumping = 12m,
        decimal teamPointsForWin = 10m,
        decimal teamPointsForLoss = 0m,
        decimal teamPointsForTie = 5m,
        decimal teamPointsForNoResult = 3m,
        decimal formatMultiplier = 1m)
    {
        TournamentId = tournamentId;
        Format = string.IsNullOrWhiteSpace(format) ? "Overall" : format;
        PointsPerRun = pointsPerRun;
        PointsPerFour = pointsPerFour;
        PointsPerSix = pointsPerSix;
        ThirtyRunBonus = thirtyRunBonus;
        FiftyRunBonus = fiftyRunBonus;
        HundredRunBonus = hundredRunBonus;
        DuckPenalty = duckPenalty;
        StrikeRateBonusHigh = strikeRateBonusHigh;
        StrikeRateHighThreshold = strikeRateHighThreshold;
        StrikeRatePenaltyLow = strikeRatePenaltyLow;
        StrikeRateLowThreshold = strikeRateLowThreshold;
        MinBallsForStrikeRate = minBallsForStrikeRate;
        PointsPerWicket = pointsPerWicket;
        PointsPerMaidenOver = pointsPerMaidenOver;
        ThreeWicketBonus = threeWicketBonus;
        FourWicketBonus = fourWicketBonus;
        FiveWicketBonus = fiveWicketBonus;
        EconomyBonusGood = economyBonusGood;
        EconomyGoodThreshold = economyGoodThreshold;
        EconomyPenaltyHigh = economyPenaltyHigh;
        EconomyHighThreshold = economyHighThreshold;
        MinOversForEconomy = minOversForEconomy;
        PointsPerCatch = pointsPerCatch;
        PointsPerRunOut = pointsPerRunOut;
        PointsPerStumping = pointsPerStumping;
        TeamPointsForWin = teamPointsForWin;
        TeamPointsForLoss = teamPointsForLoss;
        TeamPointsForTie = teamPointsForTie;
        TeamPointsForNoResult = teamPointsForNoResult;
        FormatMultiplier = formatMultiplier > 0 ? formatMultiplier : 1m;
        IsActive = true;
    }

    public RankingPointsConfig Update(
        string format,
        decimal pointsPerRun,
        decimal pointsPerFour,
        decimal pointsPerSix,
        decimal thirtyRunBonus,
        decimal fiftyRunBonus,
        decimal hundredRunBonus,
        decimal duckPenalty,
        decimal strikeRateBonusHigh,
        decimal strikeRateHighThreshold,
        decimal strikeRatePenaltyLow,
        decimal strikeRateLowThreshold,
        int minBallsForStrikeRate,
        decimal pointsPerWicket,
        decimal pointsPerMaidenOver,
        decimal threeWicketBonus,
        decimal fourWicketBonus,
        decimal fiveWicketBonus,
        decimal economyBonusGood,
        decimal economyGoodThreshold,
        decimal economyPenaltyHigh,
        decimal economyHighThreshold,
        decimal minOversForEconomy,
        decimal pointsPerCatch,
        decimal pointsPerRunOut,
        decimal pointsPerStumping,
        decimal teamPointsForWin,
        decimal teamPointsForLoss,
        decimal teamPointsForTie,
        decimal teamPointsForNoResult,
        decimal formatMultiplier,
        bool isActive)
    {
        Format = string.IsNullOrWhiteSpace(format) ? Format : format;
        PointsPerRun = pointsPerRun;
        PointsPerFour = pointsPerFour;
        PointsPerSix = pointsPerSix;
        ThirtyRunBonus = thirtyRunBonus;
        FiftyRunBonus = fiftyRunBonus;
        HundredRunBonus = hundredRunBonus;
        DuckPenalty = duckPenalty;
        StrikeRateBonusHigh = strikeRateBonusHigh;
        StrikeRateHighThreshold = strikeRateHighThreshold;
        StrikeRatePenaltyLow = strikeRatePenaltyLow;
        StrikeRateLowThreshold = strikeRateLowThreshold;
        MinBallsForStrikeRate = minBallsForStrikeRate;
        PointsPerWicket = pointsPerWicket;
        PointsPerMaidenOver = pointsPerMaidenOver;
        ThreeWicketBonus = threeWicketBonus;
        FourWicketBonus = fourWicketBonus;
        FiveWicketBonus = fiveWicketBonus;
        EconomyBonusGood = economyBonusGood;
        EconomyGoodThreshold = economyGoodThreshold;
        EconomyPenaltyHigh = economyPenaltyHigh;
        EconomyHighThreshold = economyHighThreshold;
        MinOversForEconomy = minOversForEconomy;
        PointsPerCatch = pointsPerCatch;
        PointsPerRunOut = pointsPerRunOut;
        PointsPerStumping = pointsPerStumping;
        TeamPointsForWin = teamPointsForWin;
        TeamPointsForLoss = teamPointsForLoss;
        TeamPointsForTie = teamPointsForTie;
        TeamPointsForNoResult = teamPointsForNoResult;
        FormatMultiplier = formatMultiplier > 0 ? formatMultiplier : 1m;
        IsActive = isActive;
        return this;
    }
}

public class PlayerMatchRankingPoint : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid MatchId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid PlayerId { get; private set; }
    public string Format { get; private set; } = "T20";

    // Points breakdown
    public decimal BattingPoints { get; private set; }
    public decimal BowlingPoints { get; private set; }
    public decimal FieldingPoints { get; private set; }
    public decimal BonusPenaltyPoints { get; private set; }
    public decimal TotalPoints { get; private set; }

    // Match stats snapshot
    public int RunsScored { get; private set; }
    public int BallsFaced { get; private set; }
    public int Fours { get; private set; }
    public int Sixes { get; private set; }
    public decimal OversBowled { get; private set; }
    public int MaidenOvers { get; private set; }
    public int RunsConceded { get; private set; }
    public int WicketsTaken { get; private set; }
    public int Catches { get; private set; }
    public int RunOuts { get; private set; }
    public int Stumpings { get; private set; }

    public int MatchRank { get; private set; }
    public bool IsPlayerOfTheMatch { get; private set; }
    public DateTime CalculatedOn { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private PlayerMatchRankingPoint()
    {
    }

    public PlayerMatchRankingPoint(
        Guid tournamentId,
        Guid matchId,
        Guid teamId,
        Guid playerId,
        string format)
    {
        TournamentId = tournamentId;
        MatchId = matchId;
        TeamId = teamId;
        PlayerId = playerId;
        Format = string.IsNullOrWhiteSpace(format) ? "T20" : format;
        CalculatedOn = DateTime.UtcNow;
        IsActive = true;
    }

    public PlayerMatchRankingPoint UpdatePoints(
        Guid teamId,
        string format,
        decimal battingPoints,
        decimal bowlingPoints,
        decimal fieldingPoints,
        decimal bonusPenaltyPoints,
        decimal totalPoints,
        int runsScored,
        int ballsFaced,
        int fours,
        int sixes,
        decimal oversBowled,
        int maidenOvers,
        int runsConceded,
        int wicketsTaken,
        int catches,
        int runOuts,
        int stumpings,
        int matchRank,
        bool isPlayerOfTheMatch)
    {
        TeamId = teamId;
        Format = string.IsNullOrWhiteSpace(format) ? Format : format;
        BattingPoints = battingPoints;
        BowlingPoints = bowlingPoints;
        FieldingPoints = fieldingPoints;
        BonusPenaltyPoints = bonusPenaltyPoints;
        TotalPoints = totalPoints;
        RunsScored = runsScored;
        BallsFaced = ballsFaced;
        Fours = fours;
        Sixes = sixes;
        OversBowled = oversBowled;
        MaidenOvers = maidenOvers;
        RunsConceded = runsConceded;
        WicketsTaken = wicketsTaken;
        Catches = catches;
        RunOuts = runOuts;
        Stumpings = stumpings;
        MatchRank = matchRank;
        IsPlayerOfTheMatch = isPlayerOfTheMatch;
        CalculatedOn = DateTime.UtcNow;
        return this;
    }
}
