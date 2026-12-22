namespace FSH.WebApi.Application.Cricket.MatchOfficials;

public class MatchOfficialDto : IDto
{
    public Guid Id { get; set; }

    public Guid MatchId { get; set; }

    public string OfficialName { get; set; } = string.Empty;

    public string OfficialRole { get; set; } = string.Empty;

    public string? MobileNumber { get; set; }

    public string? Email { get; set; }

    public bool IsActive { get; set; }
}