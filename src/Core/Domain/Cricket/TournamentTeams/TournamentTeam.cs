using FSH.WebApi.Domain.Cricket.Teams;
namespace FSH.WebApi.Domain.Cricket.TournamentTeams;

public class TournamentTeam : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid TeamId { get; private set; }
    public Team? Team { get; private set; }

    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentTeam()
    {
    }

    public TournamentTeam(Guid tournamentId, Guid teamId)
    {
        TournamentId = tournamentId;
        TeamId = teamId;
        IsActive = true;
    }

    public TournamentTeam Update(Guid tournamentId, Guid teamId)
    {
        TournamentId = tournamentId;
        TeamId = teamId;

        return this;
    }

    public TournamentTeam ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
