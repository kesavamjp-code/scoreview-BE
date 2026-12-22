using FSH.WebApi.Application.Cricket.LiveScoring;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;
using PlayerAwardEntity = FSH.WebApi.Domain.Cricket.PlayerAwards.PlayerAward;
using PlayerMatchStatsEntity = FSH.WebApi.Domain.Cricket.PlayerMatchStatistics.PlayerMatchStatistics;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Application.Cricket.History;

public class PlayerMatchHistoryItemDto : IDto
{
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public string MatchName { get; set; } = string.Empty;
    public DateTime MatchDate { get; set; }
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string OpponentTeamName { get; set; } = string.Empty;
    public int RunsScored { get; set; }
    public int BallsFaced { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public decimal StrikeRate { get; set; }
    public bool IsOut { get; set; }
    public decimal OversBowled { get; set; }
    public int RunsConceded { get; set; }
    public int WicketsTaken { get; set; }
    public decimal EconomyRate { get; set; }
    public int Catches { get; set; }
    public string? ResultSummary { get; set; }
}

public class PlayerCareerStatisticsDto : IDto
{
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public int MatchesPlayed { get; set; }
    public int InningsBatted { get; set; }
    public int TotalRuns { get; set; }
    public int BallsFaced { get; set; }
    public int HighestScore { get; set; }
    public decimal BattingAverage { get; set; }
    public decimal StrikeRate { get; set; }
    public int Fifties { get; set; }
    public int Hundreds { get; set; }
    public int Fours { get; set; }
    public int Sixes { get; set; }
    public int NotOuts { get; set; }
    public decimal OversBowled { get; set; }
    public int RunsConceded { get; set; }
    public int WicketsTaken { get; set; }
    public decimal BowlingAverage { get; set; }
    public decimal EconomyRate { get; set; }
    public string BestBowling { get; set; } = "0/0";
    public int FourWicketHauls { get; set; }
    public int FiveWicketHauls { get; set; }
    public int Catches { get; set; }
    public int RunOuts { get; set; }
    public int Stumpings { get; set; }
    public int AwardsCount { get; set; }
}

public class TeamMatchHistoryItemDto : IDto
{
    public Guid MatchId { get; set; }
    public Guid TournamentId { get; set; }
    public string MatchName { get; set; } = string.Empty;
    public DateTime MatchDate { get; set; }
    public Guid OpponentTeamId { get; set; }
    public string OpponentTeamName { get; set; } = string.Empty;
    public string TeamScore { get; set; } = string.Empty;
    public string OpponentScore { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public string? ResultSummary { get; set; }
}

public class TeamStatisticsDto : IDto
{
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int MatchesPlayed { get; set; }
    public int Won { get; set; }
    public int Lost { get; set; }
    public int Tied { get; set; }
    public int NoResult { get; set; }
    public decimal WinPercentage { get; set; }
    public int TotalRunsScored { get; set; }
    public int TotalRunsConceded { get; set; }
    public int HighestTotal { get; set; }
    public int LowestTotal { get; set; }
    public int TotalWicketsTaken { get; set; }
}

public class LeaderboardPlayerDto
{
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public int Matches { get; set; }
    public decimal Value { get; set; }
    public string Display { get; set; } = string.Empty;
}

public class TournamentLeaderboardDto : IDto
{
    public Guid TournamentId { get; set; }
    public List<LeaderboardPlayerDto> TopRunScorers { get; set; } = new();
    public List<LeaderboardPlayerDto> TopWicketTakers { get; set; } = new();
    public List<LeaderboardPlayerDto> MostSixes { get; set; } = new();
    public List<LeaderboardPlayerDto> BestStrikeRates { get; set; } = new();
    public List<LeaderboardPlayerDto> BestEconomies { get; set; } = new();
}

public class GetPlayerMatchHistoryRequest : IRequest<List<PlayerMatchHistoryItemDto>>
{
    public Guid PlayerId { get; set; }
    public Guid? TournamentId { get; set; }
    public GetPlayerMatchHistoryRequest(Guid playerId, Guid? tournamentId = null)
    {
        PlayerId = playerId;
        TournamentId = tournamentId;
    }
}

public class GetPlayerMatchHistoryRequestHandler : IRequestHandler<GetPlayerMatchHistoryRequest, List<PlayerMatchHistoryItemDto>>
{
    private readonly IReadRepository<PlayerMatchStatsEntity> _statsRepo;
    private readonly IReadRepository<Match> _matchRepo;
    private readonly IReadRepository<Team> _teamRepo;
    private readonly IReadRepository<MatchResultEntity> _resultRepo;

    public GetPlayerMatchHistoryRequestHandler(
        IReadRepository<PlayerMatchStatsEntity> statsRepo,
        IReadRepository<Match> matchRepo,
        IReadRepository<Team> teamRepo,
        IReadRepository<MatchResultEntity> resultRepo)
    {
        _statsRepo = statsRepo;
        _matchRepo = matchRepo;
        _teamRepo = teamRepo;
        _resultRepo = resultRepo;
    }

    public async Task<List<PlayerMatchHistoryItemDto>> Handle(GetPlayerMatchHistoryRequest request, CancellationToken cancellationToken)
    {
        var stats = (await _statsRepo.ListAsync(cancellationToken))
            .Where(s => !s.Deleted && s.PlayerId == request.PlayerId)
            .Where(s => !request.TournamentId.HasValue || s.TournamentId == request.TournamentId.Value)
            .ToList();

        var matches = (await _matchRepo.ListAsync(cancellationToken))
            .Where(m => !m.Deleted)
            .ToDictionary(m => m.Id);

        var teams = (await _teamRepo.ListAsync(cancellationToken))
            .Where(t => !t.Deleted)
            .ToDictionary(t => t.Id, t => t.Name);

        var results = (await _resultRepo.ListAsync(cancellationToken))
            .Where(r => !r.Deleted)
            .ToDictionary(r => r.MatchId);

        return stats
            .Select(s =>
            {
                matches.TryGetValue(s.MatchId, out var m);
                Guid oppId = m is null ? Guid.Empty : (m.TeamAId == s.TeamId ? m.TeamBId : m.TeamAId);
                results.TryGetValue(s.MatchId, out var res);

                return new PlayerMatchHistoryItemDto
                {
                    MatchId = s.MatchId,
                    TournamentId = s.TournamentId,
                    MatchName = m?.MatchName ?? string.Empty,
                    MatchDate = m?.MatchDate ?? s.CreatedOn,
                    TeamId = s.TeamId,
                    TeamName = teams.TryGetValue(s.TeamId, out var tn) ? tn : string.Empty,
                    OpponentTeamName = teams.TryGetValue(oppId, out var on) ? on : string.Empty,
                    RunsScored = s.RunsScored,
                    BallsFaced = s.BallsFaced,
                    Fours = s.Fours,
                    Sixes = s.Sixes,
                    StrikeRate = s.StrikeRate,
                    IsOut = s.IsOut,
                    OversBowled = s.OversBowled,
                    RunsConceded = s.RunsConceded,
                    WicketsTaken = s.WicketsTaken,
                    EconomyRate = s.EconomyRate,
                    Catches = s.Catches,
                    ResultSummary = res?.ResultDescription ?? res?.ResultType
                };
            })
            .OrderByDescending(x => x.MatchDate)
            .ToList();
    }
}

public class GetPlayerCareerStatisticsRequest : IRequest<PlayerCareerStatisticsDto>
{
    public Guid PlayerId { get; set; }
    public Guid? TournamentId { get; set; }
    public GetPlayerCareerStatisticsRequest(Guid playerId, Guid? tournamentId = null)
    {
        PlayerId = playerId;
        TournamentId = tournamentId;
    }
}

public class GetPlayerCareerStatisticsRequestHandler : IRequestHandler<GetPlayerCareerStatisticsRequest, PlayerCareerStatisticsDto>
{
    private readonly IReadRepository<Player> _playerRepo;
    private readonly IReadRepository<PlayerMatchStatsEntity> _statsRepo;
    private readonly IReadRepository<PlayerAwardEntity> _awardRepo;

    public GetPlayerCareerStatisticsRequestHandler(
        IReadRepository<Player> playerRepo,
        IReadRepository<PlayerMatchStatsEntity> statsRepo,
        IReadRepository<PlayerAwardEntity> awardRepo)
    {
        _playerRepo = playerRepo;
        _statsRepo = statsRepo;
        _awardRepo = awardRepo;
    }

    public async Task<PlayerCareerStatisticsDto> Handle(GetPlayerCareerStatisticsRequest request, CancellationToken cancellationToken)
    {
        var player = await _playerRepo.GetByIdAsync(request.PlayerId, cancellationToken)
            ?? throw new NotFoundException($"Player {request.PlayerId} not found.");

        var stats = (await _statsRepo.ListAsync(cancellationToken))
            .Where(s => !s.Deleted && s.PlayerId == request.PlayerId)
            .Where(s => !request.TournamentId.HasValue || s.TournamentId == request.TournamentId.Value)
            .ToList();

        var awards = (await _awardRepo.ListAsync(cancellationToken))
            .Where(a => !a.Deleted && a.PlayerId == request.PlayerId)
            .Where(a => !request.TournamentId.HasValue || a.TournamentId == request.TournamentId.Value)
            .ToList();

        int totalRuns = stats.Sum(s => s.RunsScored);
        int ballsFaced = stats.Sum(s => s.BallsFaced);
        int inningsBatted = stats.Count(s => s.BallsFaced > 0 || s.IsOut);
        int dismissals = stats.Count(s => s.IsOut);
        int totalLegalBalls = stats.Sum(s => s.LegalBallsBowled);
        int totalRunsConceded = stats.Sum(s => s.RunsConceded);
        int totalWickets = stats.Sum(s => s.WicketsTaken);

        var bestBowl = stats
            .OrderByDescending(s => s.WicketsTaken)
            .ThenBy(s => s.RunsConceded)
            .FirstOrDefault();

        return new PlayerCareerStatisticsDto
        {
            PlayerId = player.Id,
            PlayerName = player.PlayerName,
            MatchesPlayed = stats.Select(s => s.MatchId).Distinct().Count(),
            InningsBatted = inningsBatted,
            TotalRuns = totalRuns,
            BallsFaced = ballsFaced,
            HighestScore = stats.Count > 0 ? stats.Max(s => s.RunsScored) : 0,
            BattingAverage = dismissals > 0 ? Math.Round((decimal)totalRuns / dismissals, 2) : totalRuns,
            StrikeRate = ballsFaced > 0 ? Math.Round((totalRuns * 100m) / ballsFaced, 2) : 0m,
            Fifties = stats.Count(s => s.RunsScored >= 50 && s.RunsScored < 100),
            Hundreds = stats.Count(s => s.RunsScored >= 100),
            Fours = stats.Sum(s => s.Fours),
            Sixes = stats.Sum(s => s.Sixes),
            NotOuts = stats.Count(s => (s.BallsFaced > 0 || s.RunsScored > 0) && !s.IsOut),
            OversBowled = CricketScoringMath.LegalBallsToOversNotation(totalLegalBalls),
            RunsConceded = totalRunsConceded,
            WicketsTaken = totalWickets,
            BowlingAverage = totalWickets > 0 ? Math.Round((decimal)totalRunsConceded / totalWickets, 2) : 0m,
            EconomyRate = CricketScoringMath.CalculateRunRate(totalRunsConceded, totalLegalBalls),
            BestBowling = bestBowl is not null && bestBowl.WicketsTaken > 0 ? $"{bestBowl.WicketsTaken}/{bestBowl.RunsConceded}" : "0/0",
            FourWicketHauls = stats.Count(s => s.WicketsTaken == 4),
            FiveWicketHauls = stats.Count(s => s.WicketsTaken >= 5),
            Catches = stats.Sum(s => s.Catches),
            RunOuts = stats.Sum(s => s.RunOuts),
            Stumpings = stats.Sum(s => s.Stumpings),
            AwardsCount = awards.Count
        };
    }
}

public class GetTeamMatchHistoryRequest : IRequest<List<TeamMatchHistoryItemDto>>
{
    public Guid TeamId { get; set; }
    public Guid? TournamentId { get; set; }
    public GetTeamMatchHistoryRequest(Guid teamId, Guid? tournamentId = null)
    {
        TeamId = teamId;
        TournamentId = tournamentId;
    }
}

public class GetTeamMatchHistoryRequestHandler : IRequestHandler<GetTeamMatchHistoryRequest, List<TeamMatchHistoryItemDto>>
{
    private readonly IReadRepository<Match> _matchRepo;
    private readonly IReadRepository<Team> _teamRepo;
    private readonly IReadRepository<MatchInningsEntity> _inningsRepo;
    private readonly IReadRepository<MatchResultEntity> _resultRepo;

    public GetTeamMatchHistoryRequestHandler(
        IReadRepository<Match> matchRepo,
        IReadRepository<Team> teamRepo,
        IReadRepository<MatchInningsEntity> inningsRepo,
        IReadRepository<MatchResultEntity> resultRepo)
    {
        _matchRepo = matchRepo;
        _teamRepo = teamRepo;
        _inningsRepo = inningsRepo;
        _resultRepo = resultRepo;
    }

    public async Task<List<TeamMatchHistoryItemDto>> Handle(GetTeamMatchHistoryRequest request, CancellationToken cancellationToken)
    {
        var matches = (await _matchRepo.ListAsync(cancellationToken))
            .Where(m => !m.Deleted && (m.TeamAId == request.TeamId || m.TeamBId == request.TeamId))
            .Where(m => !request.TournamentId.HasValue || m.TournamentId == request.TournamentId.Value)
            .OrderByDescending(m => m.MatchDate)
            .ToList();

        var teams = (await _teamRepo.ListAsync(cancellationToken)).Where(t => !t.Deleted).ToDictionary(t => t.Id, t => t.Name);
        var innings = (await _inningsRepo.ListAsync(cancellationToken)).Where(i => !i.Deleted).ToList();
        var results = (await _resultRepo.ListAsync(cancellationToken)).Where(r => !r.Deleted).ToDictionary(r => r.MatchId);

        return matches.Select(m =>
        {
            Guid oppId = m.TeamAId == request.TeamId ? m.TeamBId : m.TeamAId;
            var myInn = innings.FirstOrDefault(i => i.MatchId == m.Id && i.BattingTeamId == request.TeamId);
            var oppInn = innings.FirstOrDefault(i => i.MatchId == m.Id && i.BattingTeamId == oppId);
            results.TryGetValue(m.Id, out var res);

            string outcome = res is null
                ? m.MatchStatus
                : (res.WinnerTeamId == request.TeamId
                    ? "Won"
                    : (res.WinnerTeamId.HasValue ? "Lost" : res.ResultType));

            return new TeamMatchHistoryItemDto
            {
                MatchId = m.Id,
                TournamentId = m.TournamentId,
                MatchName = m.MatchName,
                MatchDate = m.MatchDate,
                OpponentTeamId = oppId,
                OpponentTeamName = teams.TryGetValue(oppId, out var on) ? on : string.Empty,
                TeamScore = myInn is null ? "-" : $"{myInn.TotalRuns}/{myInn.TotalWickets} ({myInn.TotalOvers})",
                OpponentScore = oppInn is null ? "-" : $"{oppInn.TotalRuns}/{oppInn.TotalWickets} ({oppInn.TotalOvers})",
                Outcome = outcome,
                ResultSummary = res?.ResultDescription ?? res?.ResultType
            };
        }).ToList();
    }
}

public class GetTeamStatisticsRequest : IRequest<TeamStatisticsDto>
{
    public Guid TeamId { get; set; }
    public Guid? TournamentId { get; set; }
    public GetTeamStatisticsRequest(Guid teamId, Guid? tournamentId = null)
    {
        TeamId = teamId;
        TournamentId = tournamentId;
    }
}

public class GetTeamStatisticsRequestHandler : IRequestHandler<GetTeamStatisticsRequest, TeamStatisticsDto>
{
    private readonly IReadRepository<Team> _teamRepo;
    private readonly IReadRepository<Match> _matchRepo;
    private readonly IReadRepository<MatchInningsEntity> _inningsRepo;
    private readonly IReadRepository<MatchResultEntity> _resultRepo;

    public GetTeamStatisticsRequestHandler(
        IReadRepository<Team> teamRepo,
        IReadRepository<Match> matchRepo,
        IReadRepository<MatchInningsEntity> inningsRepo,
        IReadRepository<MatchResultEntity> resultRepo)
    {
        _teamRepo = teamRepo;
        _matchRepo = matchRepo;
        _inningsRepo = inningsRepo;
        _resultRepo = resultRepo;
    }

    public async Task<TeamStatisticsDto> Handle(GetTeamStatisticsRequest request, CancellationToken cancellationToken)
    {
        var team = await _teamRepo.GetByIdAsync(request.TeamId, cancellationToken)
            ?? throw new NotFoundException($"Team {request.TeamId} not found.");

        var matches = (await _matchRepo.ListAsync(cancellationToken))
            .Where(m => !m.Deleted && (m.TeamAId == request.TeamId || m.TeamBId == request.TeamId))
            .Where(m => !request.TournamentId.HasValue || m.TournamentId == request.TournamentId.Value)
            .ToList();

        var matchIds = matches.Select(m => m.Id).ToHashSet();
        var results = (await _resultRepo.ListAsync(cancellationToken)).Where(r => !r.Deleted && matchIds.Contains(r.MatchId)).ToList();
        var innings = (await _inningsRepo.ListAsync(cancellationToken)).Where(i => !i.Deleted && matchIds.Contains(i.MatchId)).ToList();

        int won = results.Count(r => r.WinnerTeamId == request.TeamId);
        int lost = results.Count(r => r.WinnerTeamId.HasValue && r.WinnerTeamId != request.TeamId);
        int tied = results.Count(r => r.ResultType.Contains("Tie", StringComparison.OrdinalIgnoreCase));
        int nr = results.Count(r => !r.WinnerTeamId.HasValue && !r.ResultType.Contains("Tie", StringComparison.OrdinalIgnoreCase));

        var myInnings = innings.Where(i => i.BattingTeamId == request.TeamId).ToList();
        var bowlInnings = innings.Where(i => i.BowlingTeamId == request.TeamId).ToList();

        return new TeamStatisticsDto
        {
            TeamId = team.Id,
            TeamName = team.Name,
            MatchesPlayed = results.Count,
            Won = won,
            Lost = lost,
            Tied = tied,
            NoResult = nr,
            WinPercentage = results.Count > 0 ? Math.Round((won * 100m) / results.Count, 2) : 0m,
            TotalRunsScored = myInnings.Sum(i => i.TotalRuns),
            TotalRunsConceded = bowlInnings.Sum(i => i.TotalRuns),
            HighestTotal = myInnings.Count > 0 ? myInnings.Max(i => i.TotalRuns) : 0,
            LowestTotal = myInnings.Count > 0 ? myInnings.Min(i => i.TotalRuns) : 0,
            TotalWicketsTaken = bowlInnings.Sum(i => i.TotalWickets)
        };
    }
}

public class GetTournamentLeaderboardsRequest : IRequest<TournamentLeaderboardDto>
{
    public Guid TournamentId { get; set; }
    public int Top { get; set; } = 10;
    public GetTournamentLeaderboardsRequest(Guid tournamentId, int top = 10)
    {
        TournamentId = tournamentId;
        Top = top > 0 ? top : 10;
    }
}

public class GetTournamentLeaderboardsRequestHandler : IRequestHandler<GetTournamentLeaderboardsRequest, TournamentLeaderboardDto>
{
    private readonly IReadRepository<PlayerMatchStatsEntity> _statsRepo;
    private readonly IReadRepository<Player> _playerRepo;
    private readonly IReadRepository<Team> _teamRepo;

    public GetTournamentLeaderboardsRequestHandler(
        IReadRepository<PlayerMatchStatsEntity> statsRepo,
        IReadRepository<Player> playerRepo,
        IReadRepository<Team> teamRepo)
    {
        _statsRepo = statsRepo;
        _playerRepo = playerRepo;
        _teamRepo = teamRepo;
    }

    public async Task<TournamentLeaderboardDto> Handle(GetTournamentLeaderboardsRequest request, CancellationToken cancellationToken)
    {
        var stats = (await _statsRepo.ListAsync(cancellationToken))
            .Where(s => !s.Deleted && s.TournamentId == request.TournamentId)
            .ToList();
        var players = (await _playerRepo.ListAsync(cancellationToken)).Where(p => !p.Deleted).ToDictionary(p => p.Id, p => p.PlayerName);
        var teams = (await _teamRepo.ListAsync(cancellationToken)).Where(t => !t.Deleted).ToDictionary(t => t.Id, t => t.Name);

        var grouped = stats.GroupBy(s => s.PlayerId).Select(g => new
        {
            PlayerId = g.Key,
            PlayerName = players.TryGetValue(g.Key, out var pn) ? pn : g.Key.ToString(),
            TeamName = teams.TryGetValue(g.First().TeamId, out var tn) ? tn : string.Empty,
            Matches = g.Select(x => x.MatchId).Distinct().Count(),
            Runs = g.Sum(x => x.RunsScored),
            Balls = g.Sum(x => x.BallsFaced),
            Sixes = g.Sum(x => x.Sixes),
            Wickets = g.Sum(x => x.WicketsTaken),
            LegalBalls = g.Sum(x => x.LegalBallsBowled),
            RunsConceded = g.Sum(x => x.RunsConceded)
        }).ToList();

        return new TournamentLeaderboardDto
        {
            TournamentId = request.TournamentId,
            TopRunScorers = grouped.Where(x => x.Runs > 0).OrderByDescending(x => x.Runs).Take(request.Top)
                .Select(x => new LeaderboardPlayerDto { PlayerId = x.PlayerId, PlayerName = x.PlayerName, TeamName = x.TeamName, Matches = x.Matches, Value = x.Runs, Display = $"{x.Runs} runs ({x.Balls} balls)" }).ToList(),
            TopWicketTakers = grouped.Where(x => x.Wickets > 0).OrderByDescending(x => x.Wickets).Take(request.Top)
                .Select(x => new LeaderboardPlayerDto { PlayerId = x.PlayerId, PlayerName = x.PlayerName, TeamName = x.TeamName, Matches = x.Matches, Value = x.Wickets, Display = $"{x.Wickets} wkts" }).ToList(),
            MostSixes = grouped.Where(x => x.Sixes > 0).OrderByDescending(x => x.Sixes).Take(request.Top)
                .Select(x => new LeaderboardPlayerDto { PlayerId = x.PlayerId, PlayerName = x.PlayerName, TeamName = x.TeamName, Matches = x.Matches, Value = x.Sixes, Display = $"{x.Sixes} sixes" }).ToList(),
            BestStrikeRates = grouped.Where(x => x.Balls >= 6).OrderByDescending(x => (x.Runs * 100m) / x.Balls).Take(request.Top)
                .Select(x => { decimal sr = Math.Round((x.Runs * 100m) / x.Balls, 2); return new LeaderboardPlayerDto { PlayerId = x.PlayerId, PlayerName = x.PlayerName, TeamName = x.TeamName, Matches = x.Matches, Value = sr, Display = $"SR {sr}" }; }).ToList(),
            BestEconomies = grouped.Where(x => x.LegalBalls >= 6).OrderBy(x => CricketScoringMath.CalculateRunRate(x.RunsConceded, x.LegalBalls)).Take(request.Top)
                .Select(x => { decimal eco = CricketScoringMath.CalculateRunRate(x.RunsConceded, x.LegalBalls); return new LeaderboardPlayerDto { PlayerId = x.PlayerId, PlayerName = x.PlayerName, TeamName = x.TeamName, Matches = x.Matches, Value = eco, Display = $"Econ {eco}" }; }).ToList()
        };
    }
}
