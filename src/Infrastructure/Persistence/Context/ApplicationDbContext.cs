using Finbuckle.MultiTenant;
using FSH.WebApi.Application.Common.Events;
using FSH.WebApi.Application.Common.Interfaces;
using FSH.WebApi.Domain.Catalog;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.TeamPlayers;
using FSH.WebApi.Domain.Cricket.Tournament;
using FSH.WebApi.Domain.Cricket.TournamentTeams;
using FSH.WebApi.Infrastructure.Persistence.Configuration;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.Matches;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchPlayingXI;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.Players;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.Teams;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.TeamPlayers;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.TournamentTeams;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;
using FSH.WebApi.Domain.Cricket.BallByBall;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.BallByBall;
using FSH.WebApi.Domain.Cricket.MatchInnings;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchInnings;
using FSH.WebApi.Domain.Cricket.MatchResult;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchResult;
using FSH.WebApi.Domain.Cricket.MatchOfficials;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket;
using FSH.WebApi.Infrastructure.Persistence.Configuration.Cricket.MatchOfficials;
using FSH.WebApi.Domain.Cricket.TournamentRegistrations;
using FSH.WebApi.Domain.Cricket.TeamSlots;
using FSH.WebApi.Domain.Cricket.TeamSlotBookings;
using FSH.WebApi.Domain.Cricket.TournamentRounds;
using FSH.WebApi.Domain.Cricket.TournamentGroups;
using FSH.WebApi.Domain.Cricket.TournamentGroupTeams;
using FSH.WebApi.Domain.Cricket.MatchSchedules;
using FSH.WebApi.Domain.Cricket.MatchFixtures;
using LiveMatchScoreEntity = FSH.WebApi.Domain.Cricket.LiveMatchScore.LiveMatchScore;
using MatchCommentaryEntity = FSH.WebApi.Domain.Cricket.MatchCommentary.MatchCommentary;
using MatchTossEntity = FSH.WebApi.Domain.Cricket.MatchToss.MatchToss;
using PlayerAwardEntity = FSH.WebApi.Domain.Cricket.PlayerAwards.PlayerAward;
using PlayerMatchStatsEntity = FSH.WebApi.Domain.Cricket.PlayerMatchStatistics.PlayerMatchStatistics;
using TeamMatchStatsEntity = FSH.WebApi.Domain.Cricket.TeamMatchStatistics.TeamMatchStatistics;
using TournamentPointsConfigEntity = FSH.WebApi.Domain.Cricket.TournamentPointsConfig.TournamentPointsConfig;
using TournamentPointsTableEntity = FSH.WebApi.Domain.Cricket.TournamentPointsTable.TournamentPointsTable;
using TournamentQualificationEntity = FSH.WebApi.Domain.Cricket.TournamentQualification.TournamentQualification;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;
using FSH.WebApi.Domain.Cricket.Masters;
using MatchType = FSH.WebApi.Domain.Cricket.Masters.MatchType;
using FSH.WebApi.Domain.Cricket.Rankings;
using MatchTypeMaster = FSH.WebApi.Domain.Cricket.Masters.MatchType;

namespace FSH.WebApi.Infrastructure.Persistence.Context;

public class ApplicationDbContext : BaseDbContext
{
    public ApplicationDbContext(
        ITenantInfo currentTenant,
        DbContextOptions options,
        ICurrentUser currentUser,
        ISerializerService serializer,
        IOptions<DatabaseSettings> dbSettings,
        IEventPublisher events)
        : base(currentTenant, options, currentUser, serializer, dbSettings, events)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Brand> Brands => Set<Brand>();

    // Cricket tables
    public DbSet<Tournament> Tournaments => Set<Tournament>();

    public DbSet<Team> Teams => Set<Team>();

    public DbSet<TournamentTeam> TournamentTeams => Set<TournamentTeam>();

    public DbSet<Player> Players => Set<Player>();

    public DbSet<TeamPlayer> TeamPlayers => Set<TeamPlayer>();

    public DbSet<Match> Matches => Set<Match>();

    public DbSet<MatchPlayingXIEntity> MatchPlayingXIs => Set<MatchPlayingXIEntity>();
    public DbSet<BallByBall> BallByBalls => Set<BallByBall>();
    public DbSet<MatchInnings> MatchInnings => Set<MatchInnings>();
    public DbSet<MatchResult> MatchResults => Set<MatchResult>();
    public DbSet<MatchOfficial> MatchOfficials => Set<MatchOfficial>();

    // Phase 2 - Tournament Operations & Scheduling
    public DbSet<TournamentRegistration> TournamentRegistrations => Set<TournamentRegistration>();
    public DbSet<TeamSlot> TeamSlots => Set<TeamSlot>();
    public DbSet<TeamSlotBooking> TeamSlotBookings => Set<TeamSlotBooking>();
    public DbSet<TournamentRound> TournamentRounds => Set<TournamentRound>();
    public DbSet<TournamentGroup> TournamentGroups => Set<TournamentGroup>();
    public DbSet<TournamentGroupTeam> TournamentGroupTeams => Set<TournamentGroupTeam>();
    public DbSet<TournamentRulesEntity> TournamentRules => Set<TournamentRulesEntity>();
    public DbSet<MatchSchedule> MatchSchedules => Set<MatchSchedule>();
    public DbSet<MatchFixture> MatchFixtures => Set<MatchFixture>();

    // Phase 3 - Match Operations
    public DbSet<MatchTossEntity> MatchTosses => Set<MatchTossEntity>();
    public DbSet<MatchCommentaryEntity> MatchCommentaries => Set<MatchCommentaryEntity>();

    // Phase 4 - Live Scoring & Statistics
    public DbSet<LiveMatchScoreEntity> LiveMatchScores => Set<LiveMatchScoreEntity>();
    public DbSet<PlayerMatchStatsEntity> PlayerMatchStatistics => Set<PlayerMatchStatsEntity>();
    public DbSet<TeamMatchStatsEntity> TeamMatchStatistics => Set<TeamMatchStatsEntity>();

    // Phase 5 - Points, Qualification & Awards
    public DbSet<TournamentPointsConfigEntity> TournamentPointsConfigs => Set<TournamentPointsConfigEntity>();
    public DbSet<TournamentPointsTableEntity> TournamentPointsTable => Set<TournamentPointsTableEntity>();
    public DbSet<TournamentQualificationEntity> TournamentQualifications => Set<TournamentQualificationEntity>();
    public DbSet<PlayerAwardEntity> PlayerAwards => Set<PlayerAwardEntity>();

    // Cricket Masters
    public DbSet<Ground> Grounds => Set<Ground>();
    public DbSet<TournamentCategory> TournamentCategories => Set<TournamentCategory>();
    public DbSet<BallType> BallTypes => Set<BallType>();
    public DbSet<PitchType> PitchTypes => Set<PitchType>();
    public DbSet<MatchTypeMaster> MatchTypes => Set<MatchTypeMaster>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<PlayerRole> PlayerRoles => Set<PlayerRole>();
    public DbSet<BattingStyle> BattingStyles => Set<BattingStyle>();
    public DbSet<BowlingStyle> BowlingStyles => Set<BowlingStyle>();
    public DbSet<OfficialRole> OfficialRoles => Set<OfficialRole>();
    public DbSet<ExtraType> ExtraTypes => Set<ExtraType>();
    public DbSet<WicketType> WicketTypes => Set<WicketType>();
    public DbSet<ResultType> ResultTypes => Set<ResultType>();
    public DbSet<AwardType> AwardTypes => Set<AwardType>();

    // Cricket Rankings
    public DbSet<RankingPointsConfig> RankingPointsConfigs => Set<RankingPointsConfig>();
    public DbSet<PlayerMatchRankingPoint> PlayerMatchRankingPoints => Set<PlayerMatchRankingPoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(SchemaNames.Catalog);

        // Cricket configurations
        modelBuilder.ApplyConfiguration(new TournamentConfig());
        modelBuilder.ApplyConfiguration(new TeamConfig());
        modelBuilder.ApplyConfiguration(new TournamentTeamConfig());
        modelBuilder.ApplyConfiguration(new PlayerConfig());
        modelBuilder.ApplyConfiguration(new TeamPlayerConfig());
        modelBuilder.ApplyConfiguration(new MatchConfig());
        modelBuilder.ApplyConfiguration(new MatchPlayingXIConfig());
        modelBuilder.ApplyConfiguration(new BallByBallConfig());
        modelBuilder.ApplyConfiguration(new MatchInningsConfig());
        modelBuilder.ApplyConfiguration(new MatchResultConfig());
        modelBuilder.ApplyConfiguration(new MatchOfficialConfig());

        // Phase 2 configurations
        modelBuilder.ApplyConfiguration(new TournamentRegistrationConfig());
        modelBuilder.ApplyConfiguration(new TeamSlotConfig());
        modelBuilder.ApplyConfiguration(new TeamSlotBookingConfig());
        modelBuilder.ApplyConfiguration(new TournamentRoundConfig());
        modelBuilder.ApplyConfiguration(new TournamentGroupConfig());
        modelBuilder.ApplyConfiguration(new TournamentGroupTeamConfig());
        modelBuilder.ApplyConfiguration(new TournamentRulesConfig());
        modelBuilder.ApplyConfiguration(new MatchScheduleConfig());
        modelBuilder.ApplyConfiguration(new MatchFixtureConfig());

        // Phase 3, 4, 5 configurations
        modelBuilder.ApplyConfiguration(new MatchTossConfig());
        modelBuilder.ApplyConfiguration(new MatchCommentaryConfig());
        modelBuilder.ApplyConfiguration(new LiveMatchScoreConfig());
        modelBuilder.ApplyConfiguration(new PlayerMatchStatisticsConfig());
        modelBuilder.ApplyConfiguration(new TeamMatchStatisticsConfig());
        modelBuilder.ApplyConfiguration(new TournamentPointsConfigConfig());
        modelBuilder.ApplyConfiguration(new TournamentPointsTableConfig());
        modelBuilder.ApplyConfiguration(new TournamentQualificationConfig());
        modelBuilder.ApplyConfiguration(new PlayerAwardConfig());

        // Cricket Master configurations
        modelBuilder.ApplyConfiguration(new GroundConfig());
        modelBuilder.ApplyConfiguration(new TournamentCategoryConfig());
        modelBuilder.ApplyConfiguration(new BallTypeConfig());
        modelBuilder.ApplyConfiguration(new PitchTypeConfig());
        modelBuilder.ApplyConfiguration(new MatchTypeConfig());
        modelBuilder.ApplyConfiguration(new CityConfig());
        modelBuilder.ApplyConfiguration(new PlayerRoleConfig());
        modelBuilder.ApplyConfiguration(new BattingStyleConfig());
        modelBuilder.ApplyConfiguration(new BowlingStyleConfig());
        modelBuilder.ApplyConfiguration(new OfficialRoleConfig());
        modelBuilder.ApplyConfiguration(new ExtraTypeConfig());
        modelBuilder.ApplyConfiguration(new WicketTypeConfig());
        modelBuilder.ApplyConfiguration(new ResultTypeConfig());
        modelBuilder.ApplyConfiguration(new AwardTypeConfig());

        // Cricket Ranking configurations
        modelBuilder.ApplyConfiguration(new RankingPointsConfigConfig());
        modelBuilder.ApplyConfiguration(new PlayerMatchRankingPointConfig());
    }
}
