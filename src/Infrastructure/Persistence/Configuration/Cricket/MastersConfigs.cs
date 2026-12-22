using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.Masters;
using MatchType = FSH.WebApi.Domain.Cricket.Masters.MatchType;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MatchTypeMaster = FSH.WebApi.Domain.Cricket.Masters.MatchType;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket;

public class GroundConfig : IEntityTypeConfiguration<Ground>
{
    public void Configure(EntityTypeBuilder<Ground> builder)
    {
        builder.ToTable("Grounds");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.City).HasMaxLength(100).IsRequired();
        builder.Property(x => x.State).HasMaxLength(100);
        builder.Property(x => x.Country).HasMaxLength(100);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.Landmark).HasMaxLength(200);
        builder.Property(x => x.ContactPerson).HasMaxLength(150);
        builder.Property(x => x.ContactMobile).HasMaxLength(20);
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.City);
    }
}

public class TournamentCategoryConfig : IEntityTypeConfiguration<TournamentCategory>
{
    public void Configure(EntityTypeBuilder<TournamentCategory> builder)
    {
        builder.ToTable("TournamentCategories");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class BallTypeConfig : IEntityTypeConfiguration<BallType>
{
    public void Configure(EntityTypeBuilder<BallType> builder)
    {
        builder.ToTable("BallTypes");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Color).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class PitchTypeConfig : IEntityTypeConfiguration<PitchType>
{
    public void Configure(EntityTypeBuilder<PitchType> builder)
    {
        builder.ToTable("PitchTypes");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Surface).HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class MatchTypeConfig : IEntityTypeConfiguration<MatchTypeMaster>
{
    public void Configure(EntityTypeBuilder<MatchTypeMaster> builder)
    {
        builder.ToTable("MatchTypes");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class CityConfig : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Cities");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.State).HasMaxLength(100);
        builder.Property(x => x.Country).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Pincode).HasMaxLength(20);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.Name);
    }
}

public class PlayerRoleConfig : IEntityTypeConfiguration<PlayerRole>
{
    public void Configure(EntityTypeBuilder<PlayerRole> builder)
    {
        builder.ToTable("PlayerRoles");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class BattingStyleConfig : IEntityTypeConfiguration<BattingStyle>
{
    public void Configure(EntityTypeBuilder<BattingStyle> builder)
    {
        builder.ToTable("BattingStyles");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class BowlingStyleConfig : IEntityTypeConfiguration<BowlingStyle>
{
    public void Configure(EntityTypeBuilder<BowlingStyle> builder)
    {
        builder.ToTable("BowlingStyles");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Category).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class OfficialRoleConfig : IEntityTypeConfiguration<OfficialRole>
{
    public void Configure(EntityTypeBuilder<OfficialRole> builder)
    {
        builder.ToTable("OfficialRoles");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class ExtraTypeConfig : IEntityTypeConfiguration<ExtraType>
{
    public void Configure(EntityTypeBuilder<ExtraType> builder)
    {
        builder.ToTable("ExtraTypes");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class WicketTypeConfig : IEntityTypeConfiguration<WicketType>
{
    public void Configure(EntityTypeBuilder<WicketType> builder)
    {
        builder.ToTable("WicketTypes");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class ResultTypeConfig : IEntityTypeConfiguration<ResultType>
{
    public void Configure(EntityTypeBuilder<ResultType> builder)
    {
        builder.ToTable("ResultTypes");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}

public class AwardTypeConfig : IEntityTypeConfiguration<AwardType>
{
    public void Configure(EntityTypeBuilder<AwardType> builder)
    {
        builder.ToTable("AwardTypes");
        builder.IsMultiTenant();
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.Deleted).HasDefaultValue(false);
        builder.HasIndex(x => x.DisplayOrder);
    }
}
