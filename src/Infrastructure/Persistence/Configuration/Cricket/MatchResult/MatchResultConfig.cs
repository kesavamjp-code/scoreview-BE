using Finbuckle.MultiTenant.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchResult;

public class MatchResultConfig : IEntityTypeConfiguration<MatchResultEntity>
{
    public void Configure(EntityTypeBuilder<MatchResultEntity> builder)
    {
        builder.ToTable("MatchResults");

        builder.IsMultiTenant();

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MatchId)
            .IsRequired();

        builder.Property(x => x.WinnerTeamId);

        builder.Property(x => x.ResultType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.WinByRuns);

        builder.Property(x => x.WinByWickets);

        builder.Property(x => x.ResultDescription)
            .HasMaxLength(500);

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