
namespace FSH.WebApi.Application.Cricket.TournamentTeams;

public class TournamentTeamDto : IDto
{
    public Guid Id { get; set; }

    public Guid TournamentId { get; set; }

    public string? TournamentName { get; set; }

    public Guid TeamId { get; set; }

    public string TeamName { get; set; } = default!;

    public string? TeamShortName { get; set; }

    public string? TeamLogo { get; set; }

    public bool IsActive { get; set; }
}
