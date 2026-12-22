
using Finbuckle.MultiTenant.EntityFrameworkCore;
using FSH.WebApi.Domain.Cricket.Tournament;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSH.WebApi.Infrastructure.Persistence.Configuration;

public class TournamentConfig : IEntityTypeConfiguration<Tournament>
{
    public void Configure(EntityTypeBuilder<Tournament> builder)
    {
        builder.ToTable("Tournaments");

        // Multi-tenant configuration
        builder.IsMultiTenant();

        // Primary key is inherited from AuditableEntity
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        builder.Property(t => t.Logo)
            .HasMaxLength(2048);

        builder.Property(t => t.Banner)
            .HasMaxLength(2048);

        builder.Property(t => t.City)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.OrganizerId)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.OrganizerName)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(t => t.OrganizerMobile)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.OrganizerEmail)
            .HasMaxLength(256);

        builder.Property(t => t.StartDate)
            .IsRequired();

        builder.Property(t => t.EndDate)
            .IsRequired();

        builder.Property(t => t.GroundId)
            .IsRequired();

        builder.Property(t => t.TournamentCategoryId)
            .IsRequired();

        builder.Property(t => t.BallTypeId)
            .IsRequired();

        builder.Property(t => t.PitchTypeId)
            .IsRequired();

        builder.Property(t => t.MatchTypeId)
            .IsRequired();

        builder.Property(t => t.IsActive)
            .HasDefaultValue(true);

        // Organizer lookup
        builder.HasIndex(t => t.OrganizerId);

        // Tournament name lookup
        builder.HasIndex(t => t.Name);

        // Date validation at database level
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Tournaments_DateRange",
            "\"EndDate\" >= \"StartDate\""));
    }
}
