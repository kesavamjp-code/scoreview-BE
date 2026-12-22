using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Rankings;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket;

public class RankingPointsConfigConfig : IEntityTypeConfiguration<RankingPointsConfig>
{
    public void Configure(EntityTypeBuilder<RankingPointsConfig> builder)
    {
        builder.ToTable("RankingPointsConfigs");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Format).HasMaxLength(50).HasDefaultValue("Overall");
        builder.Property(x => x.PointsPerRun).HasPrecision(6, 2);
        builder.Property(x => x.PointsPerFour).HasPrecision(6, 2);
        builder.Property(x => x.PointsPerSix).HasPrecision(6, 2);
        builder.Property(x => x.ThirtyRunBonus).HasPrecision(6, 2);
        builder.Property(x => x.FiftyRunBonus).HasPrecision(6, 2);
        builder.Property(x => x.HundredRunBonus).HasPrecision(6, 2);
        builder.Property(x => x.DuckPenalty).HasPrecision(6, 2);
        builder.Property(x => x.StrikeRateBonusHigh).HasPrecision(6, 2);
        builder.Property(x => x.StrikeRateHighThreshold).HasPrecision(6, 2);
        builder.Property(x => x.StrikeRatePenaltyLow).HasPrecision(6, 2);
        builder.Property(x => x.StrikeRateLowThreshold).HasPrecision(6, 2);
        builder.Property(x => x.PointsPerWicket).HasPrecision(6, 2);
        builder.Property(x => x.PointsPerMaidenOver).HasPrecision(6, 2);
        builder.Property(x => x.ThreeWicketBonus).HasPrecision(6, 2);
        builder.Property(x => x.FourWicketBonus).HasPrecision(6, 2);
        builder.Property(x => x.FiveWicketBonus).HasPrecision(6, 2);
        builder.Property(x => x.EconomyBonusGood).HasPrecision(6, 2);
        builder.Property(x => x.EconomyGoodThreshold).HasPrecision(6, 2);
        builder.Property(x => x.EconomyPenaltyHigh).HasPrecision(6, 2);
        builder.Property(x => x.EconomyHighThreshold).HasPrecision(6, 2);
        builder.Property(x => x.MinOversForEconomy).HasPrecision(5, 1);
        builder.Property(x => x.PointsPerCatch).HasPrecision(6, 2);
        builder.Property(x => x.PointsPerRunOut).HasPrecision(6, 2);
        builder.Property(x => x.PointsPerStumping).HasPrecision(6, 2);
        builder.Property(x => x.TeamPointsForWin).HasPrecision(6, 2);
        builder.Property(x => x.TeamPointsForLoss).HasPrecision(6, 2);
        builder.Property(x => x.TeamPointsForTie).HasPrecision(6, 2);
        builder.Property(x => x.TeamPointsForNoResult).HasPrecision(6, 2);
        builder.Property(x => x.FormatMultiplier).HasPrecision(5, 2);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => new { x.TournamentId, x.Format });
    }
}

public class PlayerMatchRankingPointConfig : IEntityTypeConfiguration<PlayerMatchRankingPoint>
{
    public void Configure(EntityTypeBuilder<PlayerMatchRankingPoint> builder)
    {
        builder.ToTable("PlayerMatchRankingPoints");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Format).HasMaxLength(50).HasDefaultValue("T20");
        builder.Property(x => x.BattingPoints).HasPrecision(8, 2);
        builder.Property(x => x.BowlingPoints).HasPrecision(8, 2);
        builder.Property(x => x.FieldingPoints).HasPrecision(8, 2);
        builder.Property(x => x.BonusPenaltyPoints).HasPrecision(8, 2);
        builder.Property(x => x.TotalPoints).HasPrecision(10, 2);
        builder.Property(x => x.OversBowled).HasPrecision(5, 1);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Match>().WithMany().HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Player>().WithMany().HasForeignKey(x => x.PlayerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.MatchId, x.PlayerId });
        builder.HasIndex(x => new { x.TournamentId, x.Format, x.PlayerId });
    }
}
