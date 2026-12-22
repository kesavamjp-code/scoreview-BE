using FSH.WebApi.Domain.Cricket.Tournament;

namespace FSH.WebApi.Domain.Cricket.Matches;

public class Match : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }

    public Guid? TournamentGroupId { get; private set; }

    public Guid? TournamentRoundId { get; private set; }

    public Guid GroundId { get; private set; }

    public Guid TeamAId { get; private set; }

    public Guid TeamBId { get; private set; }

    public string MatchName { get; private set; } = string.Empty;

    public int MatchNumber { get; private set; }

    public DateTime MatchDate { get; private set; }

    public TimeSpan StartTime { get; private set; }

    public int TotalOvers { get; private set; }

    public string MatchStatus { get; private set; } = "Scheduled";

    public bool IsActive { get; private set; } = true;

    public bool Deleted { get; set; }

    private Match()
    {
    }

    public Match(
        Guid tournamentId,
        Guid groundId,
        Guid teamAId,
        Guid teamBId,
        string matchName,
        int matchNumber,
        DateTime matchDate,
        TimeSpan startTime,
        int totalOvers,
        Guid? tournamentGroupId = null,
        Guid? tournamentRoundId = null)
    {
        TournamentId = tournamentId;
        TournamentGroupId = tournamentGroupId;
        TournamentRoundId = tournamentRoundId;
        GroundId = groundId;
        TeamAId = teamAId;
        TeamBId = teamBId;
        MatchName = matchName;
        MatchNumber = matchNumber;
        MatchDate = matchDate;
        StartTime = startTime;
        TotalOvers = totalOvers;
        MatchStatus = "Scheduled";
        IsActive = true;
    }

    public Match Update(
        Guid tournamentId,
        Guid groundId,
        Guid teamAId,
        Guid teamBId,
        string matchName,
        int matchNumber,
        DateTime matchDate,
        TimeSpan startTime,
        int totalOvers,
        Guid? tournamentGroupId = null,
        Guid? tournamentRoundId = null)
    {
        TournamentId = tournamentId;
        TournamentGroupId = tournamentGroupId;
        TournamentRoundId = tournamentRoundId;
        GroundId = groundId;
        TeamAId = teamAId;
        TeamBId = teamBId;
        MatchName = matchName;
        MatchNumber = matchNumber;
        MatchDate = matchDate;
        StartTime = startTime;
        TotalOvers = totalOvers;

        return this;
    }

    public Match UpdateStatus(string matchStatus)
    {
        MatchStatus = matchStatus;
        return this;
    }

    public Match ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}