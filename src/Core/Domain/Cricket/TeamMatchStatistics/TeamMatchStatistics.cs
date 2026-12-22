namespace FSH.WebApi.Domain.Cricket.TeamMatchStatistics;

public class TeamMatchStatistics : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public Guid TournamentId { get; private set; }
    public Guid TeamId { get; private set; }
    public int InningsNumber { get; private set; }
    public int TotalRuns { get; private set; }
    public int TotalWickets { get; private set; }
    public decimal TotalOvers { get; private set; }
    public decimal RunRate { get; private set; }
    public int Extras { get; private set; }
    public int Wides { get; private set; }
    public int NoBalls { get; private set; }
    public int Byes { get; private set; }
    public int LegByes { get; private set; }
    public int Fours { get; private set; }
    public int Sixes { get; private set; }
    public int DotBalls { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TeamMatchStatistics()
    {
    }

    public TeamMatchStatistics(
        Guid matchId,
        Guid tournamentId,
        Guid teamId,
        int inningsNumber)
    {
        MatchId = matchId;
        TournamentId = tournamentId;
        TeamId = teamId;
        InningsNumber = inningsNumber;
        IsActive = true;
    }

    public TeamMatchStatistics UpdateStats(
        Guid teamId,
        int totalRuns,
        int totalWickets,
        decimal totalOvers,
        decimal runRate,
        int extras,
        int wides,
        int noBalls,
        int byes,
        int legByes,
        int fours,
        int sixes,
        int dotBalls)
    {
        TeamId = teamId;
        TotalRuns = totalRuns;
        TotalWickets = totalWickets;
        TotalOvers = totalOvers;
        RunRate = runRate;
        Extras = extras;
        Wides = wides;
        NoBalls = noBalls;
        Byes = byes;
        LegByes = legByes;
        Fours = fours;
        Sixes = sixes;
        DotBalls = dotBalls;
        return this;
    }

    public TeamMatchStatistics ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
