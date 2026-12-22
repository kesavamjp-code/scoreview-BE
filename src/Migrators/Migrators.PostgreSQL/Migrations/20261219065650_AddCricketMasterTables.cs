using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Migrators.PostgreSQL.Migrations
{
    /// <inheritdoc />
    public partial class AddCricketMasterTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TournamentGroupId",
                schema: "Catalog",
                table: "Matches",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TournamentRoundId",
                schema: "Catalog",
                table: "Matches",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AwardTypes",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AwardTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BallTypes",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    WeightGrams = table.Column<int>(type: "integer", nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BallTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BattingStyles",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BattingStyles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BowlingStyles",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BowlingStyles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    State = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Pincode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExtraTypes",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DefaultRuns = table.Column<int>(type: "integer", nullable: false),
                    IsLegalDelivery = table.Column<bool>(type: "boolean", nullable: false),
                    CountsAgainstBowler = table.Column<bool>(type: "boolean", nullable: false),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Grounds",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Landmark = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    SeatingCapacity = table.Column<int>(type: "integer", nullable: true),
                    HasFloodLights = table.Column<bool>(type: "boolean", nullable: false),
                    PitchCount = table.Column<int>(type: "integer", nullable: false),
                    PitchTypeId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContactPerson = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ContactMobile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grounds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LiveMatchScores",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentInningsNumber = table.Column<int>(type: "integer", nullable: false),
                    BattingTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    BowlingTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    TotalRuns = table.Column<int>(type: "integer", nullable: false),
                    TotalWickets = table.Column<int>(type: "integer", nullable: false),
                    TotalOvers = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: false),
                    CurrentOverNumber = table.Column<int>(type: "integer", nullable: false),
                    CurrentBallNumber = table.Column<int>(type: "integer", nullable: false),
                    TargetRuns = table.Column<int>(type: "integer", nullable: true),
                    RequiredRuns = table.Column<int>(type: "integer", nullable: true),
                    RemainingBalls = table.Column<int>(type: "integer", nullable: true),
                    CurrentRunRate = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    RequiredRunRate = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    StrikerPlayerId = table.Column<Guid>(type: "uuid", nullable: true),
                    NonStrikerPlayerId = table.Column<Guid>(type: "uuid", nullable: true),
                    CurrentBowlerId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastBallSummary = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RecentBallsJson = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ExtrasTotal = table.Column<int>(type: "integer", nullable: false),
                    MatchStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Scheduled"),
                    LastUpdatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiveMatchScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LiveMatchScores_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchCommentaries",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    BallByBallId = table.Column<Guid>(type: "uuid", nullable: true),
                    InningsNumber = table.Column<int>(type: "integer", nullable: false),
                    OverNumber = table.Column<int>(type: "integer", nullable: false),
                    BallNumber = table.Column<int>(type: "integer", nullable: false),
                    CommentaryText = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    EventType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "General"),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsHighlight = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchCommentaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchCommentaries_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchFixtures",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentRoundId = table.Column<Guid>(type: "uuid", nullable: true),
                    TournamentGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: true),
                    FixtureNumber = table.Column<int>(type: "integer", nullable: false),
                    FixtureLabel = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    HomeTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    AwayTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    WinnerTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    PlaceholderHome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    PlaceholderAway = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ScheduledDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    GroundId = table.Column<Guid>(type: "uuid", nullable: true),
                    TotalOvers = table.Column<int>(type: "integer", nullable: false),
                    NextFixtureId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Generated"),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchFixtures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchFixtures_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchInnings",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    InningsNumber = table.Column<int>(type: "integer", nullable: false),
                    BattingTeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    BowlingTeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    TotalRuns = table.Column<int>(type: "integer", nullable: false),
                    TotalWickets = table.Column<int>(type: "integer", nullable: false),
                    TotalOvers = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchInnings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchInnings_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchOfficials",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    OfficialName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    OfficialRole = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MobileNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchOfficials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchOfficials_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchResults",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    WinnerTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    ResultType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    WinByRuns = table.Column<int>(type: "integer", nullable: true),
                    WinByWickets = table.Column<int>(type: "integer", nullable: true),
                    ResultDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchResults_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchSchedules",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: true),
                    TournamentGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    TournamentRoundId = table.Column<Guid>(type: "uuid", nullable: true),
                    TeamAId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamBId = table.Column<Guid>(type: "uuid", nullable: false),
                    GroundId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "interval", nullable: true),
                    TimeSlotLabel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PitchNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ScheduleStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Scheduled"),
                    RescheduleReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchSchedules_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchToss",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    TossWinnerTeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    TossDecision = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    BattingFirstTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    BowlingFirstTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    TossCalledByTeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    TossCall = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    TossTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TossNotes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchToss", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchToss_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MatchTypes",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DefaultOvers = table.Column<int>(type: "integer", nullable: false),
                    MaxOversPerBowler = table.Column<int>(type: "integer", nullable: false),
                    PowerplayOvers = table.Column<int>(type: "integer", nullable: false),
                    BallsPerOver = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfficialRoles",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficialRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PitchTypes",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Surface = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PitchTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerAwards",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: true),
                    PlayerId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    AwardType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AwardTitle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AwardDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerAwards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerAwards_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalSchema: "Catalog",
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerAwards_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlayerMatchStatistics",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uuid", nullable: false),
                    RunsScored = table.Column<int>(type: "integer", nullable: false),
                    BallsFaced = table.Column<int>(type: "integer", nullable: false),
                    Fours = table.Column<int>(type: "integer", nullable: false),
                    Sixes = table.Column<int>(type: "integer", nullable: false),
                    StrikeRate = table.Column<decimal>(type: "numeric(7,2)", precision: 7, scale: 2, nullable: false),
                    IsOut = table.Column<bool>(type: "boolean", nullable: false),
                    DismissalType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DismissedByBowlerId = table.Column<Guid>(type: "uuid", nullable: true),
                    OversBowled = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: false),
                    LegalBallsBowled = table.Column<int>(type: "integer", nullable: false),
                    MaidenOvers = table.Column<int>(type: "integer", nullable: false),
                    RunsConceded = table.Column<int>(type: "integer", nullable: false),
                    WicketsTaken = table.Column<int>(type: "integer", nullable: false),
                    EconomyRate = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    Wides = table.Column<int>(type: "integer", nullable: false),
                    NoBalls = table.Column<int>(type: "integer", nullable: false),
                    Catches = table.Column<int>(type: "integer", nullable: false),
                    RunOuts = table.Column<int>(type: "integer", nullable: false),
                    Stumpings = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerMatchStatistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerMatchStatistics_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerMatchStatistics_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalSchema: "Catalog",
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlayerRoles",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResultTypes",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamMatchStatistics",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    InningsNumber = table.Column<int>(type: "integer", nullable: false),
                    TotalRuns = table.Column<int>(type: "integer", nullable: false),
                    TotalWickets = table.Column<int>(type: "integer", nullable: false),
                    TotalOvers = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: false),
                    RunRate = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    Extras = table.Column<int>(type: "integer", nullable: false),
                    Wides = table.Column<int>(type: "integer", nullable: false),
                    NoBalls = table.Column<int>(type: "integer", nullable: false),
                    Byes = table.Column<int>(type: "integer", nullable: false),
                    LegByes = table.Column<int>(type: "integer", nullable: false),
                    Fours = table.Column<int>(type: "integer", nullable: false),
                    Sixes = table.Column<int>(type: "integer", nullable: false),
                    DotBalls = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamMatchStatistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamMatchStatistics_Matches_MatchId",
                        column: x => x.MatchId,
                        principalSchema: "Catalog",
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeamMatchStatistics_Teams_TeamId",
                        column: x => x.TeamId,
                        principalSchema: "Catalog",
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeamSlots",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TotalSlots = table.Column<int>(type: "integer", nullable: false),
                    BookedSlots = table.Column<int>(type: "integer", nullable: false),
                    ReservedSlots = table.Column<int>(type: "integer", nullable: false),
                    AvailableSlots = table.Column<int>(type: "integer", nullable: false),
                    RegistrationOpenDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RegistrationCloseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EntryFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "INR"),
                    SlotStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Open"),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamSlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamSlots_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentCategories",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TournamentGroups",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentRoundId = table.Column<Guid>(type: "uuid", nullable: true),
                    GroupName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    GroupCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    MaxTeams = table.Column<int>(type: "integer", nullable: false),
                    QualificationCount = table.Column<int>(type: "integer", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentGroups_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentPointsConfigs",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    PointsForWin = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    PointsForLoss = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    PointsForTie = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    PointsForNoResult = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    PointsForAbandoned = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    BonusPointEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    BonusPoints = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    UseNetRunRate = table.Column<bool>(type: "boolean", nullable: false),
                    TieBreakerOrder = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TeamsQualifyingPerGroup = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentPointsConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentPointsConfigs_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentPointsTable",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    TournamentRoundId = table.Column<Guid>(type: "uuid", nullable: true),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchesPlayed = table.Column<int>(type: "integer", nullable: false),
                    Won = table.Column<int>(type: "integer", nullable: false),
                    Lost = table.Column<int>(type: "integer", nullable: false),
                    Tied = table.Column<int>(type: "integer", nullable: false),
                    NoResult = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    RunsScored = table.Column<int>(type: "integer", nullable: false),
                    OversFaced = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    RunsConceded = table.Column<int>(type: "integer", nullable: false),
                    OversBowled = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    NetRunRate = table.Column<decimal>(type: "numeric(8,3)", precision: 8, scale: 3, nullable: false),
                    Rank = table.Column<int>(type: "integer", nullable: false),
                    IsQualified = table.Column<bool>(type: "boolean", nullable: false),
                    FormGuide = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LastCalculatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentPointsTable", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentPointsTable_Teams_TeamId",
                        column: x => x.TeamId,
                        principalSchema: "Catalog",
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TournamentPointsTable_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentQualifications",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromRoundId = table.Column<Guid>(type: "uuid", nullable: true),
                    FromGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    ToRoundId = table.Column<Guid>(type: "uuid", nullable: true),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    QualificationPosition = table.Column<int>(type: "integer", nullable: false),
                    QualificationStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Qualified"),
                    QualifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentQualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentQualifications_Teams_TeamId",
                        column: x => x.TeamId,
                        principalSchema: "Catalog",
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TournamentQualifications_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentRegistrations",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    RegisteredByUserId = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    RegistrationSource = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Self"),
                    RegistrationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    ApprovedBy = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ApprovedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ContactPerson = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    ContactMobile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ContactEmail = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    EntryFeePaid = table.Column<bool>(type: "boolean", nullable: false),
                    EntryFeeAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    PaymentReference = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentRegistrations_Teams_TeamId",
                        column: x => x.TeamId,
                        principalSchema: "Catalog",
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TournamentRegistrations_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentRounds",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    RoundType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "League"),
                    RoundOrder = table.Column<int>(type: "integer", nullable: false),
                    OversPerMatch = table.Column<int>(type: "integer", nullable: true),
                    NumberOfTeams = table.Column<int>(type: "integer", nullable: true),
                    QualificationCount = table.Column<int>(type: "integer", nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Upcoming"),
                    IsKnockout = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentRounds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentRounds_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentRules",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Format = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "T20"),
                    OversPerInnings = table.Column<int>(type: "integer", nullable: false),
                    MaxOversPerBowler = table.Column<int>(type: "integer", nullable: false),
                    PowerplayOvers = table.Column<int>(type: "integer", nullable: false),
                    BallsPerOver = table.Column<int>(type: "integer", nullable: false),
                    MinPlayersPerTeam = table.Column<int>(type: "integer", nullable: false),
                    MaxPlayersPerTeam = table.Column<int>(type: "integer", nullable: false),
                    MaxPlayingXI = table.Column<int>(type: "integer", nullable: false),
                    MaxForeignPlayers = table.Column<int>(type: "integer", nullable: true),
                    AllowSuperOver = table.Column<bool>(type: "boolean", nullable: false),
                    AllowDls = table.Column<bool>(type: "boolean", nullable: false),
                    WideBallRuns = table.Column<int>(type: "integer", nullable: false),
                    NoBallRuns = table.Column<int>(type: "integer", nullable: false),
                    FreeHitOnNoBall = table.Column<bool>(type: "boolean", nullable: false),
                    WinByTieBreakerRule = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    QualificationRule = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CustomRulesJson = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    RulesDescription = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentRules_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WicketTypes",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CreditsBowler = table.Column<bool>(type: "boolean", nullable: false),
                    RequiresFielder = table.Column<bool>(type: "boolean", nullable: false),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WicketTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamSlotBookings",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamSlotId = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentRegistrationId = table.Column<Guid>(type: "uuid", nullable: true),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    SlotNumber = table.Column<int>(type: "integer", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BookingStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Confirmed"),
                    BookedBy = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    AmountPaid = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    PaymentReference = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamSlotBookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamSlotBookings_TeamSlots_TeamSlotId",
                        column: x => x.TeamSlotId,
                        principalSchema: "Catalog",
                        principalTable: "TeamSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeamSlotBookings_Teams_TeamId",
                        column: x => x.TeamId,
                        principalSchema: "Catalog",
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeamSlotBookings_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TournamentGroupTeams",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentId = table.Column<Guid>(type: "uuid", nullable: false),
                    TournamentGroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    SeedNumber = table.Column<int>(type: "integer", nullable: true),
                    IsQualified = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TenantId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TournamentGroupTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TournamentGroupTeams_Teams_TeamId",
                        column: x => x.TeamId,
                        principalSchema: "Catalog",
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TournamentGroupTeams_TournamentGroups_TournamentGroupId",
                        column: x => x.TournamentGroupId,
                        principalSchema: "Catalog",
                        principalTable: "TournamentGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TournamentGroupTeams_Tournaments_TournamentId",
                        column: x => x.TournamentId,
                        principalSchema: "Catalog",
                        principalTable: "Tournaments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Matches_TournamentGroupId",
                schema: "Catalog",
                table: "Matches",
                column: "TournamentGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_TournamentRoundId",
                schema: "Catalog",
                table: "Matches",
                column: "TournamentRoundId");

            migrationBuilder.CreateIndex(
                name: "IX_AwardTypes_DisplayOrder",
                schema: "Catalog",
                table: "AwardTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_BallTypes_DisplayOrder",
                schema: "Catalog",
                table: "BallTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_BattingStyles_DisplayOrder",
                schema: "Catalog",
                table: "BattingStyles",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_BowlingStyles_DisplayOrder",
                schema: "Catalog",
                table: "BowlingStyles",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_Name",
                schema: "Catalog",
                table: "Cities",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraTypes_DisplayOrder",
                schema: "Catalog",
                table: "ExtraTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_Grounds_City",
                schema: "Catalog",
                table: "Grounds",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_Grounds_Name",
                schema: "Catalog",
                table: "Grounds",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_LiveMatchScores_MatchId",
                schema: "Catalog",
                table: "LiveMatchScores",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchCommentaries_MatchId_InningsNumber_OverNumber_BallNumb~",
                schema: "Catalog",
                table: "MatchCommentaries",
                columns: new[] { "MatchId", "InningsNumber", "OverNumber", "BallNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchFixtures_TournamentId_FixtureNumber",
                schema: "Catalog",
                table: "MatchFixtures",
                columns: new[] { "TournamentId", "FixtureNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchInnings_MatchId_InningsNumber",
                schema: "Catalog",
                table: "MatchInnings",
                columns: new[] { "MatchId", "InningsNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchOfficials_MatchId",
                schema: "Catalog",
                table: "MatchOfficials",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchResults_MatchId",
                schema: "Catalog",
                table: "MatchResults",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchSchedules_TournamentId_ScheduledDate",
                schema: "Catalog",
                table: "MatchSchedules",
                columns: new[] { "TournamentId", "ScheduledDate" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchToss_MatchId",
                schema: "Catalog",
                table: "MatchToss",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchTypes_DisplayOrder",
                schema: "Catalog",
                table: "MatchTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_OfficialRoles_DisplayOrder",
                schema: "Catalog",
                table: "OfficialRoles",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PitchTypes_DisplayOrder",
                schema: "Catalog",
                table: "PitchTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerAwards_PlayerId",
                schema: "Catalog",
                table: "PlayerAwards",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerAwards_TournamentId_MatchId_PlayerId",
                schema: "Catalog",
                table: "PlayerAwards",
                columns: new[] { "TournamentId", "MatchId", "PlayerId" });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchStatistics_MatchId_PlayerId",
                schema: "Catalog",
                table: "PlayerMatchStatistics",
                columns: new[] { "MatchId", "PlayerId" });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchStatistics_PlayerId",
                schema: "Catalog",
                table: "PlayerMatchStatistics",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchStatistics_TournamentId_PlayerId",
                schema: "Catalog",
                table: "PlayerMatchStatistics",
                columns: new[] { "TournamentId", "PlayerId" });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerRoles_DisplayOrder",
                schema: "Catalog",
                table: "PlayerRoles",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ResultTypes_DisplayOrder",
                schema: "Catalog",
                table: "ResultTypes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_TeamMatchStatistics_MatchId_InningsNumber",
                schema: "Catalog",
                table: "TeamMatchStatistics",
                columns: new[] { "MatchId", "InningsNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_TeamMatchStatistics_TeamId",
                schema: "Catalog",
                table: "TeamMatchStatistics",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamSlotBookings_TeamId",
                schema: "Catalog",
                table: "TeamSlotBookings",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamSlotBookings_TeamSlotId",
                schema: "Catalog",
                table: "TeamSlotBookings",
                column: "TeamSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamSlotBookings_TournamentId_TeamId",
                schema: "Catalog",
                table: "TeamSlotBookings",
                columns: new[] { "TournamentId", "TeamId" });

            migrationBuilder.CreateIndex(
                name: "IX_TeamSlots_TournamentId",
                schema: "Catalog",
                table: "TeamSlots",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentCategories_DisplayOrder",
                schema: "Catalog",
                table: "TournamentCategories",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroups_TournamentId_DisplayOrder",
                schema: "Catalog",
                table: "TournamentGroups",
                columns: new[] { "TournamentId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroupTeams_TeamId",
                schema: "Catalog",
                table: "TournamentGroupTeams",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroupTeams_TournamentGroupId_TeamId",
                schema: "Catalog",
                table: "TournamentGroupTeams",
                columns: new[] { "TournamentGroupId", "TeamId" });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentGroupTeams_TournamentId",
                schema: "Catalog",
                table: "TournamentGroupTeams",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentPointsConfigs_TournamentId",
                schema: "Catalog",
                table: "TournamentPointsConfigs",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentPointsTable_TeamId",
                schema: "Catalog",
                table: "TournamentPointsTable",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentPointsTable_TournamentId_TournamentGroupId_Rank",
                schema: "Catalog",
                table: "TournamentPointsTable",
                columns: new[] { "TournamentId", "TournamentGroupId", "Rank" });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentQualifications_TeamId",
                schema: "Catalog",
                table: "TournamentQualifications",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentQualifications_TournamentId_TeamId",
                schema: "Catalog",
                table: "TournamentQualifications",
                columns: new[] { "TournamentId", "TeamId" });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentRegistrations_TeamId",
                schema: "Catalog",
                table: "TournamentRegistrations",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentRegistrations_TournamentId_TeamId",
                schema: "Catalog",
                table: "TournamentRegistrations",
                columns: new[] { "TournamentId", "TeamId" });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentRounds_TournamentId_RoundOrder",
                schema: "Catalog",
                table: "TournamentRounds",
                columns: new[] { "TournamentId", "RoundOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentRules_TournamentId",
                schema: "Catalog",
                table: "TournamentRules",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_WicketTypes_DisplayOrder",
                schema: "Catalog",
                table: "WicketTypes",
                column: "DisplayOrder");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AwardTypes",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "BallTypes",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "BattingStyles",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "BowlingStyles",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "Cities",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ExtraTypes",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "Grounds",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "LiveMatchScores",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchCommentaries",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchFixtures",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchInnings",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchOfficials",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchResults",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchSchedules",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchToss",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "MatchTypes",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "OfficialRoles",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "PitchTypes",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "PlayerAwards",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "PlayerMatchStatistics",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "PlayerRoles",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ResultTypes",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TeamMatchStatistics",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TeamSlotBookings",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentCategories",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentGroupTeams",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentPointsConfigs",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentPointsTable",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentQualifications",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentRegistrations",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentRounds",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentRules",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "WicketTypes",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TeamSlots",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TournamentGroups",
                schema: "Catalog");

            migrationBuilder.DropIndex(
                name: "IX_Matches_TournamentGroupId",
                schema: "Catalog",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_TournamentRoundId",
                schema: "Catalog",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "TournamentGroupId",
                schema: "Catalog",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "TournamentRoundId",
                schema: "Catalog",
                table: "Matches");
        }
    }
}
