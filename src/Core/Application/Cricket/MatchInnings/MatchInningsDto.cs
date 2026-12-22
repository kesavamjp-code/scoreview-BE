
namespace FSH.WebApi.Application.Cricket.MatchInnings;

public class MatchInningsDto : IDto
{
    public Guid Id { get; set; }

    public Guid MatchId { get; set; }

    public int InningsNumber { get; set; }

    public Guid BattingTeamId { get; set; }

    public Guid BowlingTeamId { get; set; }

    public int TotalRuns { get; set; }

    public int TotalWickets { get; set; }

    public decimal TotalOvers { get; set; }

    public bool IsCompleted { get; set; }

    public bool IsActive { get; set; }
}
