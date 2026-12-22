
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.MatchPlayingXI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Finbuckle.MultiTenant.EntityFrameworkCore;

using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchPlayingXI;

public class MatchPlayingXIConfig : IEntityTypeConfiguration<MatchPlayingXIEntity>
{
    public void Configure(EntityTypeBuilder<MatchPlayingXIEntity> builder)
    {
        builder.ToTable("MatchPlayingXI");

        builder.IsMultiTenant();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BattingOrder)
            .IsRequired();

        builder.Property(x => x.IsCaptain)
            .HasDefaultValue(false);

        builder.Property(x => x.IsWicketKeeper)
            .HasDefaultValue(false);

        builder.Property(x => x.IsSubstitute)
            .HasDefaultValue(false);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => new { x.MatchId, x.PlayerId })
            .IsUnique();

        builder.HasOne<Match>()
            .WithMany()
            .HasForeignKey(x => x.MatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Team>()
            .WithMany()
            .HasForeignKey(x => x.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Player>()
            .WithMany()
            .HasForeignKey(x => x.PlayerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
