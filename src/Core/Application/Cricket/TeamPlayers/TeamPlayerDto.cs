namespace FSH.WebApi.Application.Cricket.TeamPlayers;

public class TeamPlayerDto : IDto
{
    public Guid Id { get; set; }

    public Guid TeamId { get; set; }

    public string TeamName { get; set; } = default!;

    public Guid PlayerId { get; set; }

    public string PlayerName { get; set; } = default!;

    public string? PlayerShortName { get; set; }

    public string? PlayerProfileImage { get; set; }

    public int JerseyNumber { get; set; }

    public bool IsCaptain { get; set; }

    public bool IsWicketKeeper { get; set; }

    public bool IsActive { get; set; }
}