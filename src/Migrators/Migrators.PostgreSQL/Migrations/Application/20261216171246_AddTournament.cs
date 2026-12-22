using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrators.PostgreSQL.Migrations.Application
{
    /// <inheritdoc />
    public partial class AddTournament : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tournaments",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Logo = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    Banner = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    City = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    GroundId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizerId = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    OrganizerName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    OrganizerMobile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OrganizerEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TournamentCategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    BallTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    PitchTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tournaments", x => x.Id);
                    table.CheckConstraint("CK_Tournaments_DateRange", "\"EndDate\" >= \"StartDate\"");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tournaments_Name",
                schema: "Catalog",
                table: "Tournaments",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Tournaments_OrganizerId",
                schema: "Catalog",
                table: "Tournaments",
                column: "OrganizerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tournaments",
                schema: "Catalog");
        }
    }
}
