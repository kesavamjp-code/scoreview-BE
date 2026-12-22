namespace FSH.WebApi.Shared.Notifications;

public class LiveScoreUpdatedNotification : INotificationMessage
{
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public int InningsNumber { get; set; }
    public int OverNumber { get; set; }
    public int BallNumber { get; set; }
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public decimal TotalOvers { get; set; }
    public decimal CurrentRunRate { get; set; }
    public int? TargetRuns { get; set; }
    public int? RequiredRuns { get; set; }
    public decimal RequiredRunRate { get; set; }
    public string? LastBallSummary { get; set; }
    public string? Commentary { get; set; }
    public string MatchStatus { get; set; } = string.Empty;
    public object? Scoreboard { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
