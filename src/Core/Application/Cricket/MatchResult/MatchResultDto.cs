namespace FSH.WebApi.Application.Cricket.MatchResult;

public class MatchResultDto : IDto
{
    public Guid Id { get; set; }

    public Guid MatchId { get; set; }

    public Guid? WinnerTeamId { get; set; }

    public string ResultType { get; set; } = string.Empty;

    public int? WinByRuns { get; set; }

    public int? WinByWickets { get; set; }

    public string? ResultDescription { get; set; }

    public bool IsActive { get; set; }
}