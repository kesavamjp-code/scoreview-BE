namespace FSH.WebApi.Domain.Cricket.PlayerAwards;

public class PlayerAward : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid? MatchId { get; private set; }
    public Guid PlayerId { get; private set; }
    public Guid? TeamId { get; private set; }
    public string AwardType { get; private set; } = "PlayerOfTheMatch";
    public string AwardTitle { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime AwardDate { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private PlayerAward()
    {
    }

    public PlayerAward(
        Guid tournamentId,
        Guid? matchId,
        Guid playerId,
        Guid? teamId,
        string awardType,
        string awardTitle,
        string? description,
        DateTime? awardDate)
    {
        TournamentId = tournamentId;
        MatchId = matchId;
        PlayerId = playerId;
        TeamId = teamId;
        AwardType = string.IsNullOrWhiteSpace(awardType) ? "PlayerOfTheMatch" : awardType;
        AwardTitle = string.IsNullOrWhiteSpace(awardTitle) ? AwardType : awardTitle;
        Description = description;
        AwardDate = awardDate ?? DateTime.UtcNow;
        IsActive = true;
    }

    public PlayerAward Update(
        Guid playerId,
        Guid? teamId,
        string awardType,
        string awardTitle,
        string? description,
        DateTime? awardDate)
    {
        PlayerId = playerId;
        TeamId = teamId;
        AwardType = string.IsNullOrWhiteSpace(awardType) ? AwardType : awardType;
        AwardTitle = string.IsNullOrWhiteSpace(awardTitle) ? AwardTitle : awardTitle;
        Description = description;
        AwardDate = awardDate ?? AwardDate;
        return this;
    }

    public PlayerAward ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}

