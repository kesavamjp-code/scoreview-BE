namespace FSH.WebApi.Domain.Cricket.TeamSlots;

public class TeamSlot : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public int TotalSlots { get; private set; }
    public int BookedSlots { get; private set; }
    public int ReservedSlots { get; private set; }
    public int AvailableSlots { get; private set; }
    public DateTime? RegistrationOpenDate { get; private set; }
    public DateTime? RegistrationCloseDate { get; private set; }
    public decimal EntryFee { get; private set; }
    public string Currency { get; private set; } = "INR";
    public string SlotStatus { get; private set; } = "Open";
    public string? Notes { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TeamSlot()
    {
    }

    public TeamSlot(
        Guid tournamentId,
        int totalSlots,
        int reservedSlots,
        DateTime? registrationOpenDate,
        DateTime? registrationCloseDate,
        decimal entryFee,
        string currency,
        string slotStatus,
        string? notes)
    {
        TournamentId = tournamentId;
        TotalSlots = totalSlots;
        ReservedSlots = reservedSlots;
        BookedSlots = 0;
        RegistrationOpenDate = registrationOpenDate;
        RegistrationCloseDate = registrationCloseDate;
        EntryFee = entryFee;
        Currency = string.IsNullOrWhiteSpace(currency) ? "INR" : currency;
        SlotStatus = string.IsNullOrWhiteSpace(slotStatus) ? "Open" : slotStatus;
        Notes = notes;
        IsActive = true;
        RecalculateAvailability();
    }

    public TeamSlot Update(
        int totalSlots,
        int reservedSlots,
        DateTime? registrationOpenDate,
        DateTime? registrationCloseDate,
        decimal entryFee,
        string currency,
        string slotStatus,
        string? notes)
    {
        TotalSlots = totalSlots;
        ReservedSlots = reservedSlots;
        RegistrationOpenDate = registrationOpenDate;
        RegistrationCloseDate = registrationCloseDate;
        EntryFee = entryFee;
        Currency = string.IsNullOrWhiteSpace(currency) ? "INR" : currency;
        SlotStatus = string.IsNullOrWhiteSpace(slotStatus) ? SlotStatus : slotStatus;
        Notes = notes;
        RecalculateAvailability();
        return this;
    }

    public TeamSlot IncrementBookedSlots(int count = 1)
    {
        BookedSlots = Math.Max(0, BookedSlots + count);
        RecalculateAvailability();
        return this;
    }

    public TeamSlot DecrementBookedSlots(int count = 1)
    {
        BookedSlots = Math.Max(0, BookedSlots - count);
        RecalculateAvailability();
        return this;
    }

    private void RecalculateAvailability()
    {
        AvailableSlots = Math.Max(0, TotalSlots - BookedSlots - ReservedSlots);
        if (AvailableSlots == 0 && SlotStatus == "Open")
        {
            SlotStatus = "Full";
        }
        else if (AvailableSlots > 0 && SlotStatus == "Full")
        {
            SlotStatus = "Open";
        }
    }

    public TeamSlot ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
