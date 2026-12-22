namespace FSH.WebApi.Domain.Cricket.TournamentGroupTeams;

public class TournamentGroupTeam : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid TournamentGroupId { get; private set; }
    public Guid TeamId { get; private set; }
    public int? SeedNumber { get; private set; }
    public bool IsQualified { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentGroupTeam()
    {
    }

    public TournamentGroupTeam(
        Guid tournamentId,
        Guid tournamentGroupId,
        Guid teamId,
        int? seedNumber,
        bool isQualified = false)
    {
        TournamentId = tournamentId;
        TournamentGroupId = tournamentGroupId;
        TeamId = teamId;
        SeedNumber = seedNumber;
        IsQualified = isQualified;
        IsActive = true;
    }

    public TournamentGroupTeam Update(
        Guid tournamentGroupId,
        Guid teamId,
        int? seedNumber,
        bool isQualified)
    {
        TournamentGroupId = tournamentGroupId;
        TeamId = teamId;
        SeedNumber = seedNumber;
        IsQualified = isQualified;
        return this;
    }

    public TournamentGroupTeam SetQualified(bool isQualified)
    {
        IsQualified = isQualified;
        return this;
    }

    public TournamentGroupTeam ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
