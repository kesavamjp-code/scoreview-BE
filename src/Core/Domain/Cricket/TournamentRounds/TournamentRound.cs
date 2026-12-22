namespace FSH.WebApi.Domain.Cricket.TournamentRounds;

public class TournamentRound : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string RoundType { get; private set; } = "League";
    public int RoundOrder { get; private set; }
    public int? OversPerMatch { get; private set; }
    public int? NumberOfTeams { get; private set; }
    public int? QualificationCount { get; private set; }
    public DateTime? StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public string Status { get; private set; } = "Upcoming";
    public bool IsKnockout { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentRound()
    {
    }

    public TournamentRound(
        Guid tournamentId,
        string name,
        string roundType,
        int roundOrder,
        int? oversPerMatch,
        int? numberOfTeams,
        int? qualificationCount,
        DateTime? startDate,
        DateTime? endDate,
        string status,
        bool isKnockout)
    {
        TournamentId = tournamentId;
        Name = name;
        RoundType = string.IsNullOrWhiteSpace(roundType) ? "League" : roundType;
        RoundOrder = roundOrder;
        OversPerMatch = oversPerMatch;
        NumberOfTeams = numberOfTeams;
        QualificationCount = qualificationCount;
        StartDate = startDate;
        EndDate = endDate;
        Status = string.IsNullOrWhiteSpace(status) ? "Upcoming" : status;
        IsKnockout = isKnockout;
        IsActive = true;
    }

    public TournamentRound Update(
        string name,
        string roundType,
        int roundOrder,
        int? oversPerMatch,
        int? numberOfTeams,
        int? qualificationCount,
        DateTime? startDate,
        DateTime? endDate,
        string status,
        bool isKnockout)
    {
        Name = name;
        RoundType = string.IsNullOrWhiteSpace(roundType) ? RoundType : roundType;
        RoundOrder = roundOrder;
        OversPerMatch = oversPerMatch;
        NumberOfTeams = numberOfTeams;
        QualificationCount = qualificationCount;
        StartDate = startDate;
        EndDate = endDate;
        Status = string.IsNullOrWhiteSpace(status) ? Status : status;
        IsKnockout = isKnockout;
        return this;
    }

    public TournamentRound ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
