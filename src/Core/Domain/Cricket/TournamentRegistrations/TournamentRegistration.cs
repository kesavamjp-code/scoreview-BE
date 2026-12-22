namespace FSH.WebApi.Domain.Cricket.TournamentRegistrations;

public class TournamentRegistration : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid TeamId { get; private set; }
    public string? RegisteredByUserId { get; private set; }
    public string RegistrationSource { get; private set; } = "Self";
    public DateTime RegistrationDate { get; private set; }
    public string Status { get; private set; } = "Pending";
    public string? ApprovedBy { get; private set; }
    public DateTime? ApprovedOn { get; private set; }
    public string? RejectionReason { get; private set; }
    public string? ContactPerson { get; private set; }
    public string? ContactMobile { get; private set; }
    public string? ContactEmail { get; private set; }
    public bool EntryFeePaid { get; private set; }
    public decimal? EntryFeeAmount { get; private set; }
    public string? PaymentReference { get; private set; }
    public string? Remarks { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentRegistration()
    {
    }

    public TournamentRegistration(
        Guid tournamentId,
        Guid teamId,
        string? registeredByUserId,
        string registrationSource,
        string? contactPerson,
        string? contactMobile,
        string? contactEmail,
        bool entryFeePaid,
        decimal? entryFeeAmount,
        string? paymentReference,
        string? remarks,
        string status = "Pending")
    {
        TournamentId = tournamentId;
        TeamId = teamId;
        RegisteredByUserId = registeredByUserId;
        RegistrationSource = string.IsNullOrWhiteSpace(registrationSource) ? "Self" : registrationSource;
        RegistrationDate = DateTime.UtcNow;
        Status = string.IsNullOrWhiteSpace(status) ? "Pending" : status;
        ContactPerson = contactPerson;
        ContactMobile = contactMobile;
        ContactEmail = contactEmail;
        EntryFeePaid = entryFeePaid;
        EntryFeeAmount = entryFeeAmount;
        PaymentReference = paymentReference;
        Remarks = remarks;
        IsActive = true;
    }

    public TournamentRegistration Update(
        string? contactPerson,
        string? contactMobile,
        string? contactEmail,
        bool entryFeePaid,
        decimal? entryFeeAmount,
        string? paymentReference,
        string? remarks,
        string? status = null)
    {
        ContactPerson = contactPerson;
        ContactMobile = contactMobile;
        ContactEmail = contactEmail;
        EntryFeePaid = entryFeePaid;
        EntryFeeAmount = entryFeeAmount;
        PaymentReference = paymentReference;
        Remarks = remarks;

        if (!string.IsNullOrWhiteSpace(status))
        {
            Status = status;
        }

        return this;
    }

    public TournamentRegistration Approve(string? approvedBy, string? remarks = null)
    {
        Status = "Approved";
        ApprovedBy = approvedBy;
        ApprovedOn = DateTime.UtcNow;
        RejectionReason = null;
        if (!string.IsNullOrWhiteSpace(remarks))
        {
            Remarks = remarks;
        }

        return this;
    }

    public TournamentRegistration Reject(string? rejectedBy, string? reason)
    {
        Status = "Rejected";
        ApprovedBy = rejectedBy;
        ApprovedOn = DateTime.UtcNow;
        RejectionReason = reason;
        return this;
    }

    public TournamentRegistration ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
