
using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.TournamentTeams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.TournamentTeams;

public class TournamentTeamConfig : IEntityTypeConfiguration<TournamentTeam>
{
    public void Configure(EntityTypeBuilder<TournamentTeam> builder)
    {
        builder.ToTable("TournamentTeams");

        builder.IsMultiTenant();

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TournamentId)
            .IsRequired();

        builder.Property(t => t.TeamId)
            .IsRequired();

        builder.Property(t => t.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(t => new { t.TournamentId, t.TeamId })
            .IsUnique();

        builder.HasOne<FSH.WebApi.Domain.Cricket.Tournament.Tournament>()
            .WithMany()
            .HasForeignKey(t => t.TournamentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Team)
            .WithMany()
            .HasForeignKey(t => t.TeamId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
