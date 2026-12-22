using FSH.WebApi.Domain.Cricket.Masters;
using MatchType = FSH.WebApi.Domain.Cricket.Masters.MatchType;
using FSH.WebApi.Domain.Cricket.Rankings;
using FSH.WebApi.Infrastructure.Persistence.Context;
using FSH.WebApi.Infrastructure.Persistence.Initialization;
using Microsoft.Extensions.Logging;
using MatchTypeMaster = FSH.WebApi.Domain.Cricket.Masters.MatchType;

namespace FSH.WebApi.Infrastructure.Cricket;

public class CricketMasterSeeder : ICustomSeeder
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<CricketMasterSeeder> _logger;

    public CricketMasterSeeder(ApplicationDbContext db, ILogger<CricketMasterSeeder> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        bool changed = false;

        if (!_db.TournamentCategories.Any())
        {
            _db.TournamentCategories.AddRange(
                new TournamentCategory("Open", "OPEN", "Open for all teams", 1),
                new TournamentCategory("Corporate", "CORP", "Corporate / IT company tournament", 2),
                new TournamentCategory("Club", "CLUB", "Registered cricket clubs", 3),
                new TournamentCategory("Box Cricket", "BOX", "Indoor / turf box cricket", 4),
                new TournamentCategory("College", "COLL", "College / university level", 5),
                new TournamentCategory("School", "SCH", "School level tournament", 6),
                new TournamentCategory("District", "DIST", "District championship", 7),
                new TournamentCategory("Community", "COMM", "Community / residential tournament", 8));
            changed = true;
        }

        if (!_db.BallTypes.Any())
        {
            _db.BallTypes.AddRange(
                new BallType("Leather Ball (Red)", "LEATHER_RED", "Red", 156, "Standard red leather cricket ball", 1),
                new BallType("Leather Ball (White)", "LEATHER_WHITE", "White", 156, "Limited-overs white leather ball", 2),
                new BallType("Leather Ball (Pink)", "LEATHER_PINK", "Pink", 156, "Day-night pink leather ball", 3),
                new BallType("Hard Tennis Ball", "TENNIS_HARD", "Red/Yellow", 125, "Hard tennis ball for street/local tournaments", 4),
                new BallType("Soft Tennis Ball", "TENNIS_SOFT", "Yellow", 60, "Soft tennis ball", 5),
                new BallType("Synthetic / Wind Ball", "SYNTHETIC", "White/Red", 140, "Synthetic practice/match ball", 6));
            changed = true;
        }

        if (!_db.PitchTypes.Any())
        {
            _db.PitchTypes.AddRange(
                new PitchType("Turf", "TURF", "Natural Grass / Clay", "Natural turf wicket", 1),
                new PitchType("Matting", "MATTING", "Coir / Synthetic Mat", "Matting pitch over hard surface", 2),
                new PitchType("Astro Turf", "ASTRO", "Artificial Turf", "Synthetic grass turf", 3),
                new PitchType("Concrete / Cement", "CEMENT", "Concrete", "Hard cement wicket", 4),
                new PitchType("Indoor Turf", "INDOOR", "Indoor Carpet/Turf", "Indoor box cricket surface", 5));
            changed = true;
        }

        if (!_db.MatchTypes.Any())
        {
            _db.MatchTypes.AddRange(
                new MatchTypeMaster("T20", "T20", 20, 4, 6, 6, "20 overs per side", 1),
                new MatchTypeMaster("T10", "T10", 10, 2, 3, 6, "10 overs per side", 2),
                new MatchTypeMaster("ODI (50 Overs)", "ODI", 50, 10, 10, 6, "50 overs One Day format", 3),
                new MatchTypeMaster("Limited Overs (15)", "LO15", 15, 3, 4, 6, "15 overs per side", 4),
                new MatchTypeMaster("Limited Overs (12)", "LO12", 12, 3, 3, 6, "12 overs per side", 5),
                new MatchTypeMaster("Limited Overs (8)", "LO8", 8, 2, 2, 6, "8 overs per side", 6),
                new MatchTypeMaster("Box Cricket (6 Overs)", "BOX6", 6, 2, 2, 6, "6 overs box cricket", 7),
                new MatchTypeMaster("Test Match", "TEST", 90, 0, 0, 6, "Multi-day Test format", 8));

            changed = true;
        }

        if (!_db.PlayerRoles.Any())
        {
            _db.PlayerRoles.AddRange(
                new PlayerRole("Batsman", "BAT", "Specialist batter", 1),
                new PlayerRole("Bowler", "BOWL", "Specialist bowler", 2),
                new PlayerRole("All-Rounder", "AR", "Batting and bowling all-rounder", 3),
                new PlayerRole("Wicket-Keeper", "WK", "Specialist wicket-keeper", 4),
                new PlayerRole("WK-Batsman", "WK_BAT", "Wicket-keeper batter", 5));
            changed = true;
        }

        if (!_db.BattingStyles.Any())
        {
            _db.BattingStyles.AddRange(
                new BattingStyle("Right-Hand Bat", "RHB", "Right-handed batter", 1),
                new BattingStyle("Left-Hand Bat", "LHB", "Left-handed batter", 2));
            changed = true;
        }

        if (!_db.BowlingStyles.Any())
        {
            _db.BowlingStyles.AddRange(
                new BowlingStyle("Right-Arm Fast", "RAF", "Pace", "Right-arm fast bowler", 1),
                new BowlingStyle("Right-Arm Medium", "RAM", "Pace", "Right-arm medium pace", 2),
                new BowlingStyle("Left-Arm Fast", "LAF", "Pace", "Left-arm fast bowler", 3),
                new BowlingStyle("Left-Arm Medium", "LAM", "Pace", "Left-arm medium pace", 4),
                new BowlingStyle("Right-Arm Off Spin", "RAOB", "Spin", "Right-arm off break", 5),
                new BowlingStyle("Right-Arm Leg Spin", "RALB", "Spin", "Right-arm leg break", 6),
                new BowlingStyle("Left-Arm Orthodox", "SLA", "Spin", "Slow left-arm orthodox", 7),
                new BowlingStyle("Left-Arm Wrist Spin", "LAWS", "Spin", "Left-arm chinaman", 8));
            changed = true;
        }

        if (!_db.OfficialRoles.Any())
        {
            _db.OfficialRoles.AddRange(
                new OfficialRole("On-Field Umpire", "UMPIRE", "Main standing umpire", 1),
                new OfficialRole("Leg Umpire", "LEG_UMPIRE", "Square-leg umpire", 2),
                new OfficialRole("Third Umpire", "TV_UMPIRE", "Video/third umpire", 3),
                new OfficialRole("Match Referee", "REFEREE", "Match referee", 4),
                new OfficialRole("Scorer", "SCORER", "Official live scorer", 5),
                new OfficialRole("Commentator", "COMM", "Match commentator", 6));
            changed = true;
        }

        if (!_db.ExtraTypes.Any())
        {
            _db.ExtraTypes.AddRange(
                new ExtraType("Wide", "WD", 1, false, true, "Wide ball delivery", 1),
                new ExtraType("No Ball", "NB", 1, false, true, "No ball delivery", 2),
                new ExtraType("Bye", "B", 1, true, false, "Bye runs", 3),
                new ExtraType("Leg Bye", "LB", 1, true, false, "Leg bye runs", 4),
                new ExtraType("Penalty", "P", 5, true, false, "Penalty runs", 5));
            changed = true;
        }

        if (!_db.WicketTypes.Any())
        {
            _db.WicketTypes.AddRange(
                new WicketType("Bowled", "BOWLED", true, false, "Clean bowled", 1),
                new WicketType("Caught", "CAUGHT", true, true, "Caught by fielder", 2),
                new WicketType("LBW", "LBW", true, false, "Leg before wicket", 3),
                new WicketType("Run Out", "RUNOUT", false, true, "Run out", 4),
                new WicketType("Stumped", "STUMPED", true, true, "Stumped by wicket-keeper", 5),
                new WicketType("Hit Wicket", "HITWICKET", true, false, "Hit own wicket", 6),
                new WicketType("Retired Hurt", "RETIRED_HURT", false, false, "Retired due to injury", 7),
                new WicketType("Obstructing Field", "OBSTRUCT", false, false, "Obstructing the field", 8),
                new WicketType("Timed Out", "TIMED_OUT", false, false, "Timed out", 9));
            changed = true;
        }

        if (!_db.ResultTypes.Any())
        {
            _db.ResultTypes.AddRange(
                new ResultType("Won by Runs", "WIN_RUNS", "Team batting first won by runs", 1),
                new ResultType("Won by Wickets", "WIN_WICKETS", "Team chasing won by wickets", 2),
                new ResultType("Tie", "TIE", "Match ended in a tie", 3),
                new ResultType("Super Over Win", "SUPER_OVER", "Won via super over", 4),
                new ResultType("No Result", "NO_RESULT", "Match abandoned with no result", 5),
                new ResultType("Abandoned", "ABANDONED", "Match abandoned before play", 6),
                new ResultType("Walkover", "WALKOVER", "Won by walkover / forfeit", 7),
                new ResultType("DLS Win", "DLS", "Won via Duckworth-Lewis-Stern method", 8));
            changed = true;
        }

        if (!_db.AwardTypes.Any())
        {
            _db.AwardTypes.AddRange(
                new AwardType("Player of the Match", "POTM", "Best performer in a match", 1),
                new AwardType("Player of the Tournament", "POTT", "Overall MVP of tournament", 2),
                new AwardType("Best Batsman", "BEST_BAT", "Top batting performer / Orange Cap", 3),
                new AwardType("Best Bowler", "BEST_BOWL", "Top bowling performer / Purple Cap", 4),
                new AwardType("Best Fielder", "BEST_FIELD", "Best fielding performance", 5),
                new AwardType("Emerging Player", "EMERGING", "Best young/emerging player", 6),
                new AwardType("Super Striker", "STRIKER", "Highest strike rate impact award", 7));
            changed = true;
        }

        if (!_db.Cities.Any())
        {
            _db.Cities.AddRange(
                new City("Chennai", "Tamil Nadu", "India", "600001"),
                new City("Bengaluru", "Karnataka", "India", "560001"),
                new City("Mumbai", "Maharashtra", "India", "400001"),
                new City("Hyderabad", "Telangana", "India", "500001"),
                new City("Coimbatore", "Tamil Nadu", "India", "641001"),
                new City("Madurai", "Tamil Nadu", "India", "625001"));
            changed = true;
        }

        if (!_db.RankingPointsConfigs.Any())
        {
            _db.RankingPointsConfigs.AddRange(
                new RankingPointsConfig(null, "Overall"),
                new RankingPointsConfig(null, "T20", formatMultiplier: 1.0m),
                new RankingPointsConfig(null, "T10", formatMultiplier: 0.9m),
                new RankingPointsConfig(null, "ODI", strikeRateHighThreshold: 120m, strikeRateLowThreshold: 60m, economyGoodThreshold: 4.5m, economyHighThreshold: 8.0m, formatMultiplier: 1.2m));
            changed = true;
        }

        if (changed)
        {
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Seeded default cricket master data.");
        }
    }
}
