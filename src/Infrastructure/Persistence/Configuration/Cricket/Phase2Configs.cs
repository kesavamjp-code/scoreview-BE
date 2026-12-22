using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.MatchFixtures;
using FSH.WebApi.Domain.Cricket.MatchSchedules;
using FSH.WebApi.Domain.Cricket.TeamSlotBookings;
using FSH.WebApi.Domain.Cricket.TeamSlots;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;
using FSH.WebApi.Domain.Cricket.TournamentGroups;
using FSH.WebApi.Domain.Cricket.TournamentGroupTeams;
using FSH.WebApi.Domain.Cricket.TournamentRegistrations;
using FSH.WebApi.Domain.Cricket.TournamentRounds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket;

public class TournamentRegistrationConfig : IEntityTypeConfiguration<TournamentRegistration>
{
    public void Configure(EntityTypeBuilder<TournamentRegistration> builder)
    {
        builder.ToTable("TournamentRegistrations");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RegistrationSource).HasMaxLength(50).HasDefaultValue("Self");
        builder.Property(x => x.Status).HasMaxLength(50).HasDefaultValue("Pending");
        builder.Property(x => x.RegisteredByUserId).HasMaxLength(150);
        builder.Property(x => x.ApprovedBy).HasMaxLength(150);
        builder.Property(x => x.RejectionReason).HasMaxLength(500);
        builder.Property(x => x.ContactPerson).HasMaxLength(150);
        builder.Property(x => x.ContactMobile).HasMaxLength(20);
        builder.Property(x => x.ContactEmail).HasMaxLength(150);
        builder.Property(x => x.EntryFeeAmount).HasPrecision(18, 2);
        builder.Property(x => x.PaymentReference).HasMaxLength(150);
        builder.Property(x => x.Remarks).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.TeamId });
    }
}

public class TeamSlotConfig : IEntityTypeConfiguration<TeamSlot>
{
    public void Configure(EntityTypeBuilder<TeamSlot> builder)
    {
        builder.ToTable("TeamSlots");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EntryFee).HasPrecision(18, 2);
        builder.Property(x => x.Currency).HasMaxLength(10).HasDefaultValue("INR");
        builder.Property(x => x.SlotStatus).HasMaxLength(50).HasDefaultValue("Open");
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.TournamentId);
    }
}

public class TeamSlotBookingConfig : IEntityTypeConfiguration<TeamSlotBooking>
{
    public void Configure(EntityTypeBuilder<TeamSlotBooking> builder)
    {
        builder.ToTable("TeamSlotBookings");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BookingStatus).HasMaxLength(50).HasDefaultValue("Confirmed");
        builder.Property(x => x.BookedBy).HasMaxLength(150);
        builder.Property(x => x.AmountPaid).HasPrecision(18, 2);
        builder.Property(x => x.PaymentReference).HasMaxLength(150);
        builder.Property(x => x.Remarks).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TeamSlot>().WithMany().HasForeignKey(x => x.TeamSlotId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.TeamId });
    }
}

public class TournamentRoundConfig : IEntityTypeConfiguration<TournamentRound>
{
    public void Configure(EntityTypeBuilder<TournamentRound> builder)
    {
        builder.ToTable("TournamentRounds");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.RoundType).HasMaxLength(50).HasDefaultValue("League");
        builder.Property(x => x.Status).HasMaxLength(50).HasDefaultValue("Upcoming");
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.RoundOrder });
    }
}

public class TournamentGroupConfig : IEntityTypeConfiguration<TournamentGroup>
{
    public void Configure(EntityTypeBuilder<TournamentGroup> builder)
    {
        builder.ToTable("TournamentGroups");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.GroupName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.GroupCode).HasMaxLength(20);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.DisplayOrder });
    }
}

public class TournamentGroupTeamConfig : IEntityTypeConfiguration<TournamentGroupTeam>
{
    public void Configure(EntityTypeBuilder<TournamentGroupTeam> builder)
    {
        builder.ToTable("TournamentGroupTeams");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TournamentGroup>().WithMany().HasForeignKey(x => x.TournamentGroupId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentGroupId, x.TeamId });
    }
}

public class TournamentRulesConfig : IEntityTypeConfiguration<TournamentRulesEntity>
{
    public void Configure(EntityTypeBuilder<TournamentRulesEntity> builder)
    {
        builder.ToTable("TournamentRules");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Format).HasMaxLength(50).HasDefaultValue("T20");
        builder.Property(x => x.WinByTieBreakerRule).HasMaxLength(300);
        builder.Property(x => x.QualificationRule).HasMaxLength(500);
        builder.Property(x => x.CustomRulesJson).HasMaxLength(4000);
        builder.Property(x => x.RulesDescription).HasMaxLength(2000);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.TournamentId);
    }
}

public class MatchScheduleConfig : IEntityTypeConfiguration<MatchSchedule>
{
    public void Configure(EntityTypeBuilder<MatchSchedule> builder)
    {
        builder.ToTable("MatchSchedules");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TimeSlotLabel).HasMaxLength(100);
        builder.Property(x => x.PitchNumber).HasMaxLength(50);
        builder.Property(x => x.ScheduleStatus).HasMaxLength(50).HasDefaultValue("Scheduled");
        builder.Property(x => x.RescheduleReason).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.ScheduledDate });
    }
}

public class MatchFixtureConfig : IEntityTypeConfiguration<MatchFixture>
{
    public void Configure(EntityTypeBuilder<MatchFixture> builder)
    {
        builder.ToTable("MatchFixtures");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FixtureLabel).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PlaceholderHome).HasMaxLength(150);
        builder.Property(x => x.PlaceholderAway).HasMaxLength(150);
        builder.Property(x => x.Status).HasMaxLength(50).HasDefaultValue("Generated");
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TournamentId, x.FixtureNumber });
    }
}
