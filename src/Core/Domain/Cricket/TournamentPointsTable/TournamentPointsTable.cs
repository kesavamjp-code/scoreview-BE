namespace FSH.WebApi.Domain.Cricket.TournamentPointsTable;

public class TournamentPointsTable : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid? TournamentGroupId { get; private set; }
    public Guid? TournamentRoundId { get; private set; }
    public Guid TeamId { get; private set; }
    public int MatchesPlayed { get; private set; }
    public int Won { get; private set; }
    public int Lost { get; private set; }
    public int Tied { get; private set; }
    public int NoResult { get; private set; }
    public decimal Points { get; private set; }
    public int RunsScored { get; private set; }
    public decimal OversFaced { get; private set; }
    public int RunsConceded { get; private set; }
    public decimal OversBowled { get; private set; }
    public decimal NetRunRate { get; private set; }
    public int Rank { get; private set; }
    public bool IsQualified { get; private set; }
    public string? FormGuide { get; private set; }
    public DateTime LastCalculatedOn { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentPointsTable()
    {
    }

    public TournamentPointsTable(
        Guid tournamentId,
        Guid? tournamentGroupId,
        Guid? tournamentRoundId,
        Guid teamId)
    {
        TournamentId = tournamentId;
        TournamentGroupId = tournamentGroupId;
        TournamentRoundId = tournamentRoundId;
        TeamId = teamId;
        LastCalculatedOn = DateTime.UtcNow;
        IsActive = true;
    }

    public TournamentPointsTable UpdateStanding(
        int matchesPlayed,
        int won,
        int lost,
        int tied,
        int noResult,
        decimal points,
        int runsScored,
        decimal oversFaced,
        int runsConceded,
        decimal oversBowled,
        decimal netRunRate,
        int rank,
        bool isQualified,
        string? formGuide)
    {
        MatchesPlayed = matchesPlayed;
        Won = won;
        Lost = lost;
        Tied = tied;
        NoResult = noResult;
        Points = points;
        RunsScored = runsScored;
        OversFaced = oversFaced;
        RunsConceded = runsConceded;
        OversBowled = oversBowled;
        NetRunRate = netRunRate;
        Rank = rank;
        IsQualified = isQualified;
        FormGuide = formGuide;
        LastCalculatedOn = DateTime.UtcNow;
        return this;
    }

    public TournamentPointsTable ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
