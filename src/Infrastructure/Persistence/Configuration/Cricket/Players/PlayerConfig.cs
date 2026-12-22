
using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.Players;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.Players;

public class PlayerConfig : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.ToTable("Players");

        builder.IsMultiTenant();

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PlayerName)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(p => p.ShortName)
            .HasMaxLength(100);

        builder.Property(p => p.ProfileImage)
            .HasMaxLength(2048);

        builder.Property(p => p.Gender)
            .HasMaxLength(20);

        builder.Property(p => p.Mobile)
            .HasMaxLength(20);

        builder.Property(p => p.Email)
            .HasMaxLength(256);

        builder.Property(p => p.City)
            .HasMaxLength(256);

        builder.Property(p => p.BattingStyle)
            .HasMaxLength(100);

        builder.Property(p => p.BowlingStyle)
            .HasMaxLength(100);

        builder.Property(p => p.PlayerRole)
            .HasMaxLength(100);

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(p => p.PlayerName);
        builder.HasIndex(p => p.Mobile);
    }
}
