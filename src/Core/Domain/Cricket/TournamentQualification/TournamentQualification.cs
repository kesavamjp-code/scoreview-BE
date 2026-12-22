namespace FSH.WebApi.Domain.Cricket.TournamentQualification;

public class TournamentQualification : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid? FromRoundId { get; private set; }
    public Guid? FromGroupId { get; private set; }
    public Guid? ToRoundId { get; private set; }
    public Guid TeamId { get; private set; }
    public int QualificationPosition { get; private set; }
    public string QualificationStatus { get; private set; } = "Qualified";
    public DateTime QualifiedOn { get; private set; }
    public string? Remarks { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentQualification()
    {
    }

    public TournamentQualification(
        Guid tournamentId,
        Guid? fromRoundId,
        Guid? fromGroupId,
        Guid? toRoundId,
        Guid teamId,
        int qualificationPosition,
        string qualificationStatus,
        string? remarks)
    {
        TournamentId = tournamentId;
        FromRoundId = fromRoundId;
        FromGroupId = fromGroupId;
        ToRoundId = toRoundId;
        TeamId = teamId;
        QualificationPosition = qualificationPosition;
        QualificationStatus = string.IsNullOrWhiteSpace(qualificationStatus) ? "Qualified" : qualificationStatus;
        QualifiedOn = DateTime.UtcNow;
        Remarks = remarks;
        IsActive = true;
    }

    public TournamentQualification Update(
        Guid? fromRoundId,
        Guid? fromGroupId,
        Guid? toRoundId,
        int qualificationPosition,
        string qualificationStatus,
        string? remarks)
    {
        FromRoundId = fromRoundId;
        FromGroupId = fromGroupId;
        ToRoundId = toRoundId;
        QualificationPosition = qualificationPosition;
        QualificationStatus = string.IsNullOrWhiteSpace(qualificationStatus) ? QualificationStatus : qualificationStatus;
        Remarks = remarks;
        return this;
    }

    public TournamentQualification ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
