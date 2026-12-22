namespace FSH.WebApi.Application.Cricket.Players;

public class PlayerDto : IDto
{
    public Guid Id { get; set; }

    public string PlayerName { get; set; } = default!;

    public string? ShortName { get; set; }

    public string? ProfileImage { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public string? City { get; set; }

    public string? BattingStyle { get; set; }

    public string? BowlingStyle { get; set; }

    public string? PlayerRole { get; set; }

    public bool IsActive { get; set; }
}