namespace FSH.WebApi.Domain.Cricket.MatchFixtures;

public class MatchFixture : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid? TournamentRoundId { get; private set; }
    public Guid? TournamentGroupId { get; private set; }
    public Guid? MatchId { get; private set; }
    public int FixtureNumber { get; private set; }
    public string FixtureLabel { get; private set; } = string.Empty;
    public Guid? HomeTeamId { get; private set; }
    public Guid? AwayTeamId { get; private set; }
    public Guid? WinnerTeamId { get; private set; }
    public string? PlaceholderHome { get; private set; }
    public string? PlaceholderAway { get; private set; }
    public DateTime? ScheduledDate { get; private set; }
    public TimeSpan? StartTime { get; private set; }
    public Guid? GroundId { get; private set; }
    public int TotalOvers { get; private set; } = 20;
    public Guid? NextFixtureId { get; private set; }
    public string Status { get; private set; } = "Generated";
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private MatchFixture()
    {
    }

    public MatchFixture(
        Guid tournamentId,
        Guid? tournamentRoundId,
        Guid? tournamentGroupId,
        Guid? matchId,
        int fixtureNumber,
        string fixtureLabel,
        Guid? homeTeamId,
        Guid? awayTeamId,
        string? placeholderHome,
        string? placeholderAway,
        DateTime? scheduledDate,
        TimeSpan? startTime,
        Guid? groundId,
        int totalOvers,
        Guid? nextFixtureId,
        string status = "Generated")
    {
        TournamentId = tournamentId;
        TournamentRoundId = tournamentRoundId;
        TournamentGroupId = tournamentGroupId;
        MatchId = matchId;
        FixtureNumber = fixtureNumber;
        FixtureLabel = fixtureLabel;
        HomeTeamId = homeTeamId;
        AwayTeamId = awayTeamId;
        PlaceholderHome = placeholderHome;
        PlaceholderAway = placeholderAway;
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        GroundId = groundId;
        TotalOvers = totalOvers > 0 ? totalOvers : 20;
        NextFixtureId = nextFixtureId;
        Status = string.IsNullOrWhiteSpace(status) ? "Generated" : status;
        IsActive = true;
    }

    public MatchFixture Update(
        Guid? tournamentRoundId,
        Guid? tournamentGroupId,
        Guid? matchId,
        int fixtureNumber,
        string fixtureLabel,
        Guid? homeTeamId,
        Guid? awayTeamId,
        Guid? winnerTeamId,
        string? placeholderHome,
        string? placeholderAway,
        DateTime? scheduledDate,
        TimeSpan? startTime,
        Guid? groundId,
        int totalOvers,
        Guid? nextFixtureId,
        string status)
    {
        TournamentRoundId = tournamentRoundId;
        TournamentGroupId = tournamentGroupId;
        MatchId = matchId;
        FixtureNumber = fixtureNumber;
        FixtureLabel = fixtureLabel;
        HomeTeamId = homeTeamId;
        AwayTeamId = awayTeamId;
        WinnerTeamId = winnerTeamId;
        PlaceholderHome = placeholderHome;
        PlaceholderAway = placeholderAway;
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        GroundId = groundId;
        TotalOvers = totalOvers > 0 ? totalOvers : TotalOvers;
        NextFixtureId = nextFixtureId;
        Status = string.IsNullOrWhiteSpace(status) ? Status : status;
        return this;
    }

    public MatchFixture LinkMatch(Guid matchId)
    {
        MatchId = matchId;
        Status = "Scheduled";
        return this;
    }

    public MatchFixture ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
