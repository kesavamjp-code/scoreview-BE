namespace FSH.WebApi.Domain.Cricket.TournamentGroups;

public class TournamentGroup : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid? TournamentRoundId { get; private set; }
    public string GroupName { get; private set; } = string.Empty;
    public string? GroupCode { get; private set; }
    public int MaxTeams { get; private set; }
    public int QualificationCount { get; private set; } = 2;
    public int DisplayOrder { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentGroup()
    {
    }

    public TournamentGroup(
        Guid tournamentId,
        Guid? tournamentRoundId,
        string groupName,
        string? groupCode,
        int maxTeams,
        int qualificationCount,
        int displayOrder,
        string? description)
    {
        TournamentId = tournamentId;
        TournamentRoundId = tournamentRoundId;
        GroupName = groupName;
        GroupCode = groupCode;
        MaxTeams = maxTeams;
        QualificationCount = qualificationCount;
        DisplayOrder = displayOrder;
        Description = description;
        IsActive = true;
    }

    public TournamentGroup Update(
        Guid? tournamentRoundId,
        string groupName,
        string? groupCode,
        int maxTeams,
        int qualificationCount,
        int displayOrder,
        string? description)
    {
        TournamentRoundId = tournamentRoundId;
        GroupName = groupName;
        GroupCode = groupCode;
        MaxTeams = maxTeams;
        QualificationCount = qualificationCount;
        DisplayOrder = displayOrder;
        Description = description;
        return this;
    }

    public TournamentGroup ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
