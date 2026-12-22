
namespace FSH.WebApi.Application.Cricket.Tournaments;

public class TournamentDto : IDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public string? Logo { get; set; }

    public string? Banner { get; set; }

    public string City { get; set; } = default!;

    public Guid GroundId { get; set; }

    public string OrganizerId { get; set; } = default!;

    public string OrganizerName { get; set; } = default!;

    public string OrganizerMobile { get; set; } = default!;

    public string? OrganizerEmail { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public Guid TournamentCategoryId { get; set; }

    public Guid BallTypeId { get; set; }

    public Guid PitchTypeId { get; set; }

    public Guid MatchTypeId { get; set; }

    public bool IsActive { get; set; }
}
