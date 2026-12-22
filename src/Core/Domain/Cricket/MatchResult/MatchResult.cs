namespace FSH.WebApi.Domain.Cricket.MatchResult;

public class MatchResult : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public Guid? WinnerTeamId { get; private set; }
    public string ResultType { get; private set; } = string.Empty;
    public int? WinByRuns { get; private set; }
    public int? WinByWickets { get; private set; }
    public string? ResultDescription { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    public MatchResult(
        Guid matchId,
        Guid? winnerTeamId,
        string resultType,
        int? winByRuns,
        int? winByWickets,
        string? resultDescription)
    {
        MatchId = matchId;
        WinnerTeamId = winnerTeamId;
        ResultType = resultType;
        WinByRuns = winByRuns;
        WinByWickets = winByWickets;
        ResultDescription = resultDescription;
    }

    public MatchResult Update(
        Guid? winnerTeamId,
        string resultType,
        int? winByRuns,
        int? winByWickets,
        string? resultDescription)
    {
        WinnerTeamId = winnerTeamId;
        ResultType = resultType;
        WinByRuns = winByRuns;
        WinByWickets = winByWickets;
        ResultDescription = resultDescription;

        return this;
    }

    public MatchResult ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}