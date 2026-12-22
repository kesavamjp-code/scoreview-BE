
namespace FSH.WebApi.Domain.Cricket.Players;

public class Player : AuditableEntity, IAggregateRoot
{
    public string PlayerName { get; private set; } = string.Empty;
    public string? ShortName { get; private set; }
    public string? ProfileImage { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    public string? Gender { get; private set; }
    public string? Mobile { get; private set; }
    public string? Email { get; private set; }
    public string? City { get; private set; }
    public string? BattingStyle { get; private set; }
    public string? BowlingStyle { get; private set; }
    public string? PlayerRole { get; private set; }

    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private Player()
    {
    }

    public Player(
        string playerName,
        string? shortName,
        string? profileImage,
        DateTime? dateOfBirth,
        string? gender,
        string? mobile,
        string? email,
        string? city,
        string? battingStyle,
        string? bowlingStyle,
        string? playerRole)
    {
        PlayerName = playerName;
        ShortName = shortName;
        ProfileImage = profileImage;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        Mobile = mobile;
        Email = email;
        City = city;
        BattingStyle = battingStyle;
        BowlingStyle = bowlingStyle;
        PlayerRole = playerRole;
        IsActive = true;
    }

    public Player Update(
        string playerName,
        string? shortName,
        string? profileImage,
        DateTime? dateOfBirth,
        string? gender,
        string? mobile,
        string? email,
        string? city,
        string? battingStyle,
        string? bowlingStyle,
        string? playerRole)
    {
        PlayerName = playerName;
        ShortName = shortName;
        ProfileImage = profileImage;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        Mobile = mobile;
        Email = email;
        City = city;
        BattingStyle = battingStyle;
        BowlingStyle = bowlingStyle;
        PlayerRole = playerRole;

        return this;
    }

    public Player ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
