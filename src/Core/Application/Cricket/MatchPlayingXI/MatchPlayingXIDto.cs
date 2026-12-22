
namespace FSH.WebApi.Application.Cricket.MatchPlayingXI;

public class MatchPlayingXIDto : IDto
{
    public Guid Id { get; set; }

    public Guid MatchId { get; set; }
    public string MatchName { get; set; } = default!;

    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = default!;
    public string TeamShortName { get; set; } = default!;

    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = default!;
    public string? PlayerShortName { get; set; }
    public string? ProfileImage { get; set; }

    public int BattingOrder { get; set; }

    public bool IsCaptain { get; set; }
    public bool IsWicketKeeper { get; set; }
    public bool IsSubstitute { get; set; }

    public bool IsActive { get; set; }
}
