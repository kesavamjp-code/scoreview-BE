namespace FSH.WebApi.Application.Cricket.LiveScoring;

public class LiveMatchScoreDto : IDto
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public int CurrentInningsNumber { get; set; }
    public Guid? BattingTeamId { get; set; }
    public Guid? BowlingTeamId { get; set; }
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public decimal TotalOvers { get; set; }
    public int CurrentOverNumber { get; set; }
    public int CurrentBallNumber { get; set; }
    public int? TargetRuns { get; set; }
    public int? RequiredRuns { get; set; }
    public int? RemainingBalls { get; set; }
    public decimal CurrentRunRate { get; set; }
    public decimal RequiredRunRate { get; set; }
    public Guid? StrikerPlayerId { get; set; }
    public Guid? NonStrikerPlayerId { get; set; }
    public Guid? CurrentBowlerId { get; set; }
    public string? LastBallSummary { get; set; }
    public string? RecentBallsJson { get; set; }
    public int ExtrasTotal { get; set; }
    public string MatchStatus { get; set; } = string.Empty;
    public DateTime LastUpdatedOn { get; set; }
}

public class PlayerMatchStatisticsDto : IDto
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public Guid TeamId { get; set; }
    public Guid PlayerId { get; set; }
    public string? PlayerName { get; set; }
    public int RunsScored { get; set; }
    public int BallsFaced { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public decimal StrikeRate { get; set; }
    public bool IsOut { get; set; }
    public string? DismissalType { get; set; }
    public Guid? DismissedByBowlerId { get; set; }
    public decimal OversBowled { get; set; }
    public int LegalBallsBowled { get; set; }
    public int MaidenOvers { get; set; }
    public int RunsConceded { get; set; }
    public int WicketsTaken { get; set; }
    public decimal EconomyRate { get; set; }
    public int Wides { get; set; }
    public int NoBalls { get; set; }
    public int Catches { get; set; }
    public int RunOuts { get; set; }
    public int Stumpings { get; set; }
}

public class TeamMatchStatisticsDto : IDto
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public Guid TeamId { get; set; }
    public string? TeamName { get; set; }
    public int InningsNumber { get; set; }
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public decimal TotalOvers { get; set; }
    public decimal RunRate { get; set; }
    public int Extras { get; set; }
    public int Wides { get; set; }
    public int NoBalls { get; set; }
    public int Byes { get; set; }
    public int LegByes { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public int DotBalls { get; set; }
}

public class InningsSummaryDto
{
    public int InningsNumber { get; set; }
    public Guid BattingTeamId { get; set; }
    public string BattingTeamName { get; set; } = string.Empty;
    public Guid BowlingTeamId { get; set; }
    public string BowlingTeamName { get; set; } = string.Empty;
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public decimal TotalOvers { get; set; }
    public decimal RunRate { get; set; }
    public int Extras { get; set; }
    public bool IsCompleted { get; set; }
}

public class MatchScoreboardDto : IDto
{
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public string MatchName { get; set; } = string.Empty;
    public int MatchNumber { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public DateTime MatchDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public int TotalOvers { get; set; }
    public string MatchStatus { get; set; } = string.Empty;

    public Guid TeamAId { get; set; }
    public string TeamAName { get; set; } = string.Empty;
    public Guid TeamBId { get; set; }
    public string TeamBName { get; set; } = string.Empty;

    public string? TossSummary { get; set; }
    public string? ResultSummary { get; set; }

    public int CurrentInningsNumber { get; set; }
    public Guid? BattingTeamId { get; set; }
    public string? BattingTeamName { get; set; }
    public Guid? BowlingTeamId { get; set; }
    public string? BowlingTeamName { get; set; }
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public decimal CurrentOvers { get; set; }
    public decimal CurrentRunRate { get; set; }
    public int? TargetRuns { get; set; }
    public int? RequiredRuns { get; set; }
    public int? RemainingBalls { get; set; }
    public decimal RequiredRunRate { get; set; }
    public int ExtrasTotal { get; set; }
    public string? LastBallSummary { get; set; }
    public List<string> RecentBalls { get; set; } = new();

    public PlayerMatchStatisticsDto? Striker { get; set; }
    public PlayerMatchStatisticsDto? NonStriker { get; set; }
    public PlayerMatchStatisticsDto? CurrentBowler { get; set; }

    public List<InningsSummaryDto> Innings { get; set; } = new();
    public List<string> LatestCommentary { get; set; } = new();
    public DateTime LastUpdatedOn { get; set; }
}

public class BattingCardEntryDto
{
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public int Runs { get; set; }
    public int Balls { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public decimal StrikeRate { get; set; }
    public bool IsOut { get; set; }
    public string DismissalText { get; set; } = "not out";
}

public class BowlingCardEntryDto
{
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public decimal Overs { get; set; }
    public int Maidens { get; set; }
    public int Runs { get; set; }
    public int Wickets { get; set; }
    public decimal Economy { get; set; }
    public int Wides { get; set; }
    public int NoBalls { get; set; }
}

public class FallOfWicketDto
{
    public int WicketNumber { get; set; }
    public int Score { get; set; }
    public decimal Overs { get; set; }
    public Guid? DismissedPlayerId { get; set; }
    public string? DismissedPlayerName { get; set; }
}

public class InningsScorecardDto
{
    public int InningsNumber { get; set; }
    public Guid BattingTeamId { get; set; }
    public string BattingTeamName { get; set; } = string.Empty;
    public Guid BowlingTeamId { get; set; }
    public string BowlingTeamName { get; set; } = string.Empty;
    public int TotalRuns { get; set; }
    public int TotalWickets { get; set; }
    public decimal TotalOvers { get; set; }
    public decimal RunRate { get; set; }
    public bool IsCompleted { get; set; }
    public int Extras { get; set; }
    public int Wides { get; set; }
    public int NoBalls { get; set; }
    public int Byes { get; set; }
    public int LegByes { get; set; }
    public List<BattingCardEntryDto> BattingCard { get; set; } = new();
    public List<BowlingCardEntryDto> BowlingCard { get; set; } = new();
    public List<FallOfWicketDto> FallOfWickets { get; set; } = new();
}

public class MatchScorecardDto : IDto
{
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public string MatchName { get; set; } = string.Empty;
    public int MatchNumber { get; set; }
    public DateTime MatchDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public int TotalOvers { get; set; }
    public string MatchStatus { get; set; } = string.Empty;
    public string TeamAName { get; set; } = string.Empty;
    public string TeamBName { get; set; } = string.Empty;
    public string? TossSummary { get; set; }
    public string? ResultSummary { get; set; }
    public List<string> Officials { get; set; } = new();
    public List<string> Awards { get; set; } = new();
    public List<InningsScorecardDto> InningsScorecards { get; set; } = new();
}
