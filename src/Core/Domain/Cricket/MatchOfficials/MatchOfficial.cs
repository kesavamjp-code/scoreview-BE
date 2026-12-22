namespace FSH.WebApi.Domain.Cricket.MatchOfficials;

public class MatchOfficial : AuditableEntity, IAggregateRoot
{
    public Guid MatchId { get; private set; }
    public string OfficialName { get; private set; } = string.Empty;
    public string OfficialRole { get; private set; } = string.Empty;
    public string? MobileNumber { get; private set; }
    public string? Email { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    public MatchOfficial(
        Guid matchId,
        string officialName,
        string officialRole,
        string? mobileNumber,
        string? email)
    {
        MatchId = matchId;
        OfficialName = officialName;
        OfficialRole = officialRole;
        MobileNumber = mobileNumber;
        Email = email;
    }

    public MatchOfficial Update(
        string officialName,
        string officialRole,
        string? mobileNumber,
        string? email)
    {
        OfficialName = officialName;
        OfficialRole = officialRole;
        MobileNumber = mobileNumber;
        Email = email;

        return this;
    }

    public MatchOfficial ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}