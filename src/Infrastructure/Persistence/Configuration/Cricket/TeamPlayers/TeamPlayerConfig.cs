using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.TeamPlayers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.TeamPlayers;

public class TeamPlayerConfig : IEntityTypeConfiguration<TeamPlayer>
{
    public void Configure(EntityTypeBuilder<TeamPlayer> builder)
    {
        builder.ToTable("TeamPlayers");

        builder.IsMultiTenant();

        builder.HasKey(tp => tp.Id);

        builder.Property(tp => tp.TeamId)
            .IsRequired();

        builder.Property(tp => tp.PlayerId)
            .IsRequired();

        builder.Property(tp => tp.JerseyNumber)
            .IsRequired();

        builder.Property(tp => tp.IsCaptain)
            .HasDefaultValue(false);

        builder.Property(tp => tp.IsWicketKeeper)
            .HasDefaultValue(false);

        builder.Property(tp => tp.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(tp => new { tp.TeamId, tp.PlayerId })
            .IsUnique();

        builder.HasOne(tp => tp.Team)
            .WithMany()
            .HasForeignKey(tp => tp.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(tp => tp.Player)
            .WithMany()
            .HasForeignKey(tp => tp.PlayerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}