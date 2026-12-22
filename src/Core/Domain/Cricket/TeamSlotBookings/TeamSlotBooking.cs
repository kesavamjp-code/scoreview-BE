namespace FSH.WebApi.Domain.Cricket.TeamSlotBookings;

public class TeamSlotBooking : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid TeamSlotId { get; private set; }
    public Guid? TournamentRegistrationId { get; private set; }
    public Guid TeamId { get; private set; }
    public int SlotNumber { get; private set; }
    public DateTime BookingDate { get; private set; }
    public string BookingStatus { get; private set; } = "Confirmed";
    public string? BookedBy { get; private set; }
    public decimal? AmountPaid { get; private set; }
    public string? PaymentReference { get; private set; }
    public string? Remarks { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TeamSlotBooking()
    {
    }

    public TeamSlotBooking(
        Guid tournamentId,
        Guid teamSlotId,
        Guid? tournamentRegistrationId,
        Guid teamId,
        int slotNumber,
        string bookingStatus,
        string? bookedBy,
        decimal? amountPaid,
        string? paymentReference,
        string? remarks)
    {
        TournamentId = tournamentId;
        TeamSlotId = teamSlotId;
        TournamentRegistrationId = tournamentRegistrationId;
        TeamId = teamId;
        SlotNumber = slotNumber;
        BookingDate = DateTime.UtcNow;
        BookingStatus = string.IsNullOrWhiteSpace(bookingStatus) ? "Pending" : bookingStatus;
        BookedBy = bookedBy;
        AmountPaid = amountPaid;
        PaymentReference = paymentReference;
        Remarks = remarks;
        IsActive = true;
    }

    public TeamSlotBooking Update(
        int slotNumber,
        string bookingStatus,
        decimal? amountPaid,
        string? paymentReference,
        string? remarks)
    {
        SlotNumber = slotNumber;
        BookingStatus = string.IsNullOrWhiteSpace(bookingStatus) ? BookingStatus : bookingStatus;
        AmountPaid = amountPaid;
        PaymentReference = paymentReference;
        Remarks = remarks;
        return this;
    }

    public TeamSlotBooking Confirm(string? paymentReference = null, decimal? amountPaid = null)
    {
        BookingStatus = "Confirmed";
        if (!string.IsNullOrWhiteSpace(paymentReference))
        {
            PaymentReference = paymentReference;
        }

        if (amountPaid.HasValue)
        {
            AmountPaid = amountPaid;
        }

        return this;
    }

    public TeamSlotBooking Cancel(string? remarks = null)
    {
        BookingStatus = "Cancelled";
        if (!string.IsNullOrWhiteSpace(remarks))
        {
            Remarks = remarks;
        }

        return this;
    }

    public TeamSlotBooking ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
