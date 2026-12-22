namespace FSH.WebApi.Domain.Cricket.PlayerMatchStatistics;

public class PlayerMatchStatistics : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public Guid TournamentId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid PlayerId { get; private set; }

    // Batting
    public int RunsScored { get; private set; }
    public int BallsFaced { get; private set; }
    public int Fours { get; private set; }
    public int Sixes { get; private set; }
    public decimal StrikeRate { get; private set; }
    public bool IsOut { get; private set; }
    public string? DismissalType { get; private set; }
    public Guid? DismissedByBowlerId { get; private set; }

    // Bowling
    public decimal OversBowled { get; private set; }
    public int LegalBallsBowled { get; private set; }
    public int MaidenOvers { get; private set; }
    public int RunsConceded { get; private set; }
    public int WicketsTaken { get; private set; }
    public decimal EconomyRate { get; private set; }
    public int Wides { get; private set; }
    public int NoBalls { get; private set; }

    // Fielding
    public int Catches { get; private set; }
    public int RunOuts { get; private set; }
    public int Stumpings { get; private set; }

    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private PlayerMatchStatistics()
    {
    }

    public PlayerMatchStatistics(
        Guid matchId,
        Guid tournamentId,
        Guid teamId,
        Guid playerId)
    {
        MatchId = matchId;
        TournamentId = tournamentId;
        TeamId = teamId;
        PlayerId = playerId;
        IsActive = true;
    }

    public PlayerMatchStatistics UpdateStats(
        Guid teamId,
        int runsScored,
        int ballsFaced,
        int fours,
        int sixes,
        decimal strikeRate,
        bool isOut,
        string? dismissalType,
        Guid? dismissedByBowlerId,
        decimal oversBowled,
        int legalBallsBowled,
        int maidenOvers,
        int runsConceded,
        int wicketsTaken,
        decimal economyRate,
        int wides,
        int noBalls,
        int catches,
        int runOuts,
        int stumpings)
    {
        TeamId = teamId;
        RunsScored = runsScored;
        BallsFaced = ballsFaced;
        Fours = fours;
        Sixes = sixes;
        StrikeRate = strikeRate;
        IsOut = isOut;
        DismissalType = dismissalType;
        DismissedByBowlerId = dismissedByBowlerId;
        OversBowled = oversBowled;
        LegalBallsBowled = legalBallsBowled;
        MaidenOvers = maidenOvers;
        RunsConceded = runsConceded;
        WicketsTaken = wicketsTaken;
        EconomyRate = economyRate;
        Wides = wides;
        NoBalls = noBalls;
        Catches = catches;
        RunOuts = runOuts;
        Stumpings = stumpings;
        return this;
    }

    public PlayerMatchStatistics ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
