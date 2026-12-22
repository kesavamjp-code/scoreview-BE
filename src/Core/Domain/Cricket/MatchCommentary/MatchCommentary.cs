namespace FSH.WebApi.Domain.Cricket.MatchCommentary;

public class MatchCommentary : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public Guid? BallByBallId { get; private set; }
    public int InningsNumber { get; private set; }
    public int OverNumber { get; private set; }
    public int BallNumber { get; private set; }
    public string CommentaryText { get; private set; } = string.Empty;
    public string EventType { get; private set; } = "General";
    public DateTime Timestamp { get; private set; }
    public bool IsHighlight { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private MatchCommentary()
    {
    }

    public MatchCommentary(
        Guid matchId,
        Guid? ballByBallId,
        int inningsNumber,
        int overNumber,
        int ballNumber,
        string commentaryText,
        string eventType,
        bool isHighlight = false)
    {
        MatchId = matchId;
        BallByBallId = ballByBallId;
        InningsNumber = inningsNumber;
        OverNumber = overNumber;
        BallNumber = ballNumber;
        CommentaryText = commentaryText;
        EventType = string.IsNullOrWhiteSpace(eventType) ? "General" : eventType;
        Timestamp = DateTime.UtcNow;
        IsHighlight = isHighlight;
        IsActive = true;
    }

    public MatchCommentary Update(
        string commentaryText,
        string eventType,
        bool isHighlight)
    {
        CommentaryText = commentaryText;
        EventType = string.IsNullOrWhiteSpace(eventType) ? EventType : eventType;
        IsHighlight = isHighlight;
        return this;
    }

    public MatchCommentary ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
