using Finbuckle.MultiTenant.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MatchOfficialEntity = FSH.WebApi.Domain.Cricket.MatchOfficials.MatchOfficial;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchOfficials;

public class MatchOfficialConfig : IEntityTypeConfiguration<MatchOfficialEntity>
{
    public void Configure(EntityTypeBuilder<MatchOfficialEntity> builder)
    {
        builder.ToTable("MatchOfficials");

        builder.IsMultiTenant();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MatchId)
            .IsRequired();

        builder.Property(x => x.OfficialName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.OfficialRole)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.MobileNumber)
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.Property(x => x.Deleted)
            .HasDefaultValue(false);

        builder.HasOne<FSH.WebApi.Domain.Cricket.Matches.Match>()
            .WithMany()
            .HasForeignKey(x => x.MatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.MatchId);
    }
}