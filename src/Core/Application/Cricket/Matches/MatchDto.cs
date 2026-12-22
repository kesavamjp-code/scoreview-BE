namespace FSH.WebApi.Application.Cricket.Matches;

public class MatchDto : IDto
{
    public Guid Id { get; set; }

    public Guid TournamentId { get; set; }

    public string TournamentName { get; set; } = default!;

    public Guid? TournamentGroupId { get; set; }

    public Guid? TournamentRoundId { get; set; }

    public Guid GroundId { get; set; }

    public string GroundName { get; set; } = default!;

    public Guid TeamAId { get; set; }

    public string TeamAName { get; set; } = default!;

    public Guid TeamBId { get; set; }

    public string TeamBName { get; set; } = default!;

    public string MatchName { get; set; } = default!;

    public int MatchNumber { get; set; }

    public DateTime MatchDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public int TotalOvers { get; set; }

    public string MatchStatus { get; set; } = default!;

    public bool IsActive { get; set; }
}