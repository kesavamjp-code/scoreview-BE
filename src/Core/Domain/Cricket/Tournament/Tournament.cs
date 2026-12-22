
namespace FSH.WebApi.Domain.Cricket.Tournament;

public class Tournament : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string? Logo { get; private set; }

    public string? Banner { get; private set; }

    public string City { get; private set; } = string.Empty;

    // Ground master reference
    public Guid GroundId { get; private set; }

    // Organizer information
    public string OrganizerId { get; private set; } = string.Empty;

    public string OrganizerName { get; private set; } = string.Empty;

    public string OrganizerMobile { get; private set; } = string.Empty;

    public string? OrganizerEmail { get; private set; }

    // Tournament dates
    public DateTime StartDate { get; private set; }

    public DateTime EndDate { get; private set; }

    // Master references
    public Guid TournamentCategoryId { get; private set; }

    public Guid BallTypeId { get; private set; }

    public Guid PitchTypeId { get; private set; }

    public Guid MatchTypeId { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool Deleted { get; set; }

    public DateTime? DeletedOn { get; set; }

    private Tournament()
    {
    }

    public Tournament(
        string name,
        string? description,
        string? logo,
        string? banner,
        string city,
        Guid groundId,
        string organizerId,
        string organizerName,
        string organizerMobile,
        string? organizerEmail,
        DateTime startDate,
        DateTime endDate,
        Guid tournamentCategoryId,
        Guid ballTypeId,
        Guid pitchTypeId,
        Guid matchTypeId)
    {
        Name = name;
        Description = description;
        Logo = logo;
        Banner = banner;
        City = city;
        GroundId = groundId;
        OrganizerId = organizerId;
        OrganizerName = organizerName;
        OrganizerMobile = organizerMobile;
        OrganizerEmail = organizerEmail;
        StartDate = startDate;
        EndDate = endDate;
        TournamentCategoryId = tournamentCategoryId;
        BallTypeId = ballTypeId;
        PitchTypeId = pitchTypeId;
        MatchTypeId = matchTypeId;
        IsActive = true;
    }

    public Tournament Update(
        string name,
        string? description,
        string? logo,
        string? banner,
        string city,
        Guid groundId,
        string organizerName,
        string organizerMobile,
        string? organizerEmail,
        DateTime startDate,
        DateTime endDate,
        Guid tournamentCategoryId,
        Guid ballTypeId,
        Guid pitchTypeId,
        Guid matchTypeId)
    {
        Name = name;
        Description = description;
        Logo = logo;
        Banner = banner;
        City = city;
        GroundId = groundId;
        OrganizerName = organizerName;
        OrganizerMobile = organizerMobile;
        OrganizerEmail = organizerEmail;
        StartDate = startDate;
        EndDate = endDate;
        TournamentCategoryId = tournamentCategoryId;
        BallTypeId = ballTypeId;
        PitchTypeId = pitchTypeId;
        MatchTypeId = matchTypeId;

        return this;
    }

    public Tournament ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
