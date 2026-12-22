
using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.Matches;

public class MatchConfig : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("Matches");

        builder.IsMultiTenant();

        builder.HasKey(m => m.Id);

        builder.Property(m => m.TournamentId)
            .IsRequired();

        builder.Property(m => m.TournamentGroupId);

        builder.Property(m => m.TournamentRoundId);

        builder.Property(m => m.GroundId)
            .IsRequired();

        builder.Property(m => m.TeamAId)
            .IsRequired();

        builder.Property(m => m.TeamBId)
            .IsRequired();

        builder.Property(m => m.MatchName)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(m => m.MatchNumber)
            .IsRequired();

        builder.Property(m => m.MatchDate)
            .IsRequired();

        builder.Property(m => m.StartTime)
            .IsRequired();

        builder.Property(m => m.TotalOvers)
            .IsRequired();

        builder.Property(m => m.MatchStatus)
            .HasMaxLength(50)
            .HasDefaultValue("Scheduled");

        builder.Property(m => m.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(m => new { m.TournamentId, m.MatchNumber })
            .IsUnique();

        builder.HasIndex(m => m.TournamentGroupId);
        builder.HasIndex(m => m.TournamentRoundId);

        builder.HasOne<Tournament>()
            .WithMany()
            .HasForeignKey(m => m.TournamentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Team>()
            .WithMany()
            .HasForeignKey(m => m.TeamAId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Team>()
            .WithMany()
            .HasForeignKey(m => m.TeamBId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
