namespace FSH.WebApi.Domain.Cricket.MatchSchedules;

public class MatchSchedule : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public Guid? MatchId { get; private set; }
    public Guid? TournamentGroupId { get; private set; }
    public Guid? TournamentRoundId { get; private set; }
    public Guid TeamAId { get; private set; }
    public Guid TeamBId { get; private set; }
    public Guid GroundId { get; private set; }
    public DateTime ScheduledDate { get; private set; }
    public TimeSpan StartTime { get; private set; }
    public TimeSpan? EndTime { get; private set; }
    public string? TimeSlotLabel { get; private set; }
    public string? PitchNumber { get; private set; }
    public string ScheduleStatus { get; private set; } = "Scheduled";
    public string? RescheduleReason { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private MatchSchedule()
    {
    }

    public MatchSchedule(
        Guid tournamentId,
        Guid? matchId,
        Guid? tournamentGroupId,
        Guid? tournamentRoundId,
        Guid teamAId,
        Guid teamBId,
        Guid groundId,
        DateTime scheduledDate,
        TimeSpan startTime,
        TimeSpan? endTime,
        string? timeSlotLabel,
        string? pitchNumber,
        string scheduleStatus = "Scheduled")
    {
        TournamentId = tournamentId;
        MatchId = matchId;
        TournamentGroupId = tournamentGroupId;
        TournamentRoundId = tournamentRoundId;
        TeamAId = teamAId;
        TeamBId = teamBId;
        GroundId = groundId;
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        EndTime = endTime;
        TimeSlotLabel = timeSlotLabel;
        PitchNumber = pitchNumber;
        ScheduleStatus = string.IsNullOrWhiteSpace(scheduleStatus) ? "Scheduled" : scheduleStatus;
        IsActive = true;
    }

    public MatchSchedule Update(
        Guid? matchId,
        Guid? tournamentGroupId,
        Guid? tournamentRoundId,
        Guid teamAId,
        Guid teamBId,
        Guid groundId,
        DateTime scheduledDate,
        TimeSpan startTime,
        TimeSpan? endTime,
        string? timeSlotLabel,
        string? pitchNumber,
        string scheduleStatus,
        string? rescheduleReason)
    {
        MatchId = matchId;
        TournamentGroupId = tournamentGroupId;
        TournamentRoundId = tournamentRoundId;
        TeamAId = teamAId;
        TeamBId = teamBId;
        GroundId = groundId;
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        EndTime = endTime;
        TimeSlotLabel = timeSlotLabel;
        PitchNumber = pitchNumber;
        ScheduleStatus = string.IsNullOrWhiteSpace(scheduleStatus) ? ScheduleStatus : scheduleStatus;
        RescheduleReason = rescheduleReason;
        return this;
    }

    public MatchSchedule Reschedule(
        DateTime scheduledDate,
        TimeSpan startTime,
        TimeSpan? endTime,
        Guid? groundId,
        string? reason)
    {
        ScheduledDate = scheduledDate;
        StartTime = startTime;
        EndTime = endTime;
        if (groundId.HasValue)
        {
            GroundId = groundId.Value;
        }

        ScheduleStatus = "Rescheduled";
        RescheduleReason = reason;
        return this;
    }

    public MatchSchedule ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
