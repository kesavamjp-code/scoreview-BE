
namespace FSH.WebApi.Application.Cricket.BallByBall;

public class BallByBallDto : IDto
{
    public Guid Id { get; set; }

    public Guid MatchId { get; set; }

    public int InningsNumber { get; set; }

    public int OverNumber { get; set; }

    public int BallNumber { get; set; }

    public Guid? BatsmanId { get; set; }

    public Guid? BowlerId { get; set; }

    public int RunsScored { get; set; }

    public int ExtraRuns { get; set; }

    public string? ExtraType { get; set; }

    public bool IsWicket { get; set; }

    public string? WicketType { get; set; }

    public Guid? DismissedPlayerId { get; set; }

    public bool IsActive { get; set; }
}
