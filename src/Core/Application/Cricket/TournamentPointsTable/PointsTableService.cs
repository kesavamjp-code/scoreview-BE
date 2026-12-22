using FSH.WebApi.Application.Cricket.LiveScoring;
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.TournamentGroups;
using FSH.WebApi.Domain.Cricket.TournamentGroupTeams;
using FSH.WebApi.Domain.Cricket.TournamentTeams;
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;
using TournamentPointsConfigEntity = FSH.WebApi.Domain.Cricket.TournamentPointsConfig.TournamentPointsConfig;
using TournamentPointsTableEntity = FSH.WebApi.Domain.Cricket.TournamentPointsTable.TournamentPointsTable;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Application.Cricket.TournamentPointsTable;

public class TournamentPointsTableDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public string? GroupName { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int MatchesPlayed { get; set; }
    public int Won { get; set; }
    public int Lost { get; set; }
    public int Tied { get; set; }
    public int NoResult { get; set; }
    public decimal Points { get; set; }
    public int RunsScored { get; set; }
    public decimal OversFaced { get; set; }
    public int RunsConceded { get; set; }
    public decimal OversBowled { get; set; }
    public decimal NetRunRate { get; set; }
    public int Rank { get; set; }
    public bool IsQualified { get; set; }
    public string? FormGuide { get; set; }
    public DateTime LastCalculatedOn { get; set; }
}

public class GroupPointsTableDto : IDto
{
    public Guid? GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public List<TournamentPointsTableDto> Standings { get; set; } = new();
}

public interface IPointsTableService : ITransientService
{
    Task<List<GroupPointsTableDto>> RecalculateAsync(Guid tournamentId, CancellationToken cancellationToken = default);
    Task<List<GroupPointsTableDto>> GetPointsTableAsync(Guid tournamentId, Guid? groupId = null, CancellationToken cancellationToken = default);
}

public class PointsTableService : IPointsTableService
{
    private readonly IRepositoryWithEvents<TournamentPointsTableEntity> _pointsTableRepo;
    private readonly IReadRepository<TournamentPointsConfigEntity> _configRepo;
    private readonly IReadRepository<TournamentRulesEntity> _rulesRepo;
    private readonly IReadRepository<TournamentGroup> _groupRepo;
    private readonly IReadRepository<TournamentGroupTeam> _groupTeamRepo;
    private readonly IReadRepository<TournamentTeam> _tournamentTeamRepo;
    private readonly IReadRepository<Team> _teamRepo;
    private readonly IReadRepository<Match> _matchRepo;
    private readonly IReadRepository<MatchResultEntity> _resultRepo;
    private readonly IReadRepository<MatchInningsEntity> _inningsRepo;

    public PointsTableService(
        IRepositoryWithEvents<TournamentPointsTableEntity> pointsTableRepo,
        IReadRepository<TournamentPointsConfigEntity> configRepo,
        IReadRepository<TournamentRulesEntity> rulesRepo,
        IReadRepository<TournamentGroup> groupRepo,
        IReadRepository<TournamentGroupTeam> groupTeamRepo,
        IReadRepository<TournamentTeam> tournamentTeamRepo,
        IReadRepository<Team> teamRepo,
        IReadRepository<Match> matchRepo,
        IReadRepository<MatchResultEntity> resultRepo,
        IReadRepository<MatchInningsEntity> inningsRepo)
    {
        _pointsTableRepo = pointsTableRepo;
        _configRepo = configRepo;
        _rulesRepo = rulesRepo;
        _groupRepo = groupRepo;
        _groupTeamRepo = groupTeamRepo;
        _tournamentTeamRepo = tournamentTeamRepo;
        _teamRepo = teamRepo;
        _matchRepo = matchRepo;
        _resultRepo = resultRepo;
        _inningsRepo = inningsRepo;
    }

    public async Task<List<GroupPointsTableDto>> RecalculateAsync(Guid tournamentId, CancellationToken cancellationToken = default)
    {
        var config = (await _configRepo.ListAsync(cancellationToken))
            .FirstOrDefault(c => !c.Deleted && c.TournamentId == tournamentId);

        decimal ptsWin = config?.PointsForWin ?? 2m;
        decimal ptsLoss = config?.PointsForLoss ?? 0m;
        decimal ptsTie = config?.PointsForTie ?? 1m;
        decimal ptsNR = config?.PointsForNoResult ?? 1m;
        decimal ptsAbandoned = config?.PointsForAbandoned ?? 1m;
        int defaultQualCount = config?.TeamsQualifyingPerGroup ?? 2;
        string tieBreakerOrder = config?.TieBreakerOrder ?? "Points,NetRunRate,Wins";

        var rules = (await _rulesRepo.ListAsync(cancellationToken))
            .FirstOrDefault(r => !r.Deleted && r.TournamentId == tournamentId);
        int ballsPerOver = rules?.BallsPerOver > 0 ? rules.BallsPerOver : 6;

        var teams = (await _teamRepo.ListAsync(cancellationToken))
            .Where(t => !t.Deleted)
            .ToDictionary(t => t.Id, t => t.Name);

        var groups = (await _groupRepo.ListAsync(cancellationToken))
            .Where(g => !g.Deleted && g.TournamentId == tournamentId)
            .OrderBy(g => g.DisplayOrder)
            .ToList();

        var groupTeams = (await _groupTeamRepo.ListAsync(cancellationToken))
            .Where(gt => !gt.Deleted && gt.TournamentId == tournamentId)
            .ToList();

        var tournamentTeams = (await _tournamentTeamRepo.ListAsync(cancellationToken))
            .Where(tt => !tt.Deleted && tt.TournamentId == tournamentId)
            .Select(tt => tt.TeamId)
            .Distinct()
            .ToList();

        var matches = (await _matchRepo.ListAsync(cancellationToken))
            .Where(m => !m.Deleted && m.TournamentId == tournamentId)
            .OrderBy(m => m.MatchDate)
            .ThenBy(m => m.MatchNumber)
            .ToList();

        var matchIds = matches.Select(m => m.Id).ToHashSet();
        var results = (await _resultRepo.ListAsync(cancellationToken))
            .Where(r => !r.Deleted && matchIds.Contains(r.MatchId))
            .ToList();

        var allInnings = (await _inningsRepo.ListAsync(cancellationToken))
            .Where(i => !i.Deleted && matchIds.Contains(i.MatchId))
            .ToList();

        var existingRows = (await _pointsTableRepo.ListAsync(cancellationToken))
            .Where(p => !p.Deleted && p.TournamentId == tournamentId)
            .ToList();

        // Determine buckets: groups if configured, otherwise single overall bucket
        var buckets = new List<(Guid? GroupId, string GroupName, Guid? RoundId, int QualCount, List<Guid> TeamIds)>();
        if (groups.Count > 0)
        {
            foreach (var g in groups)
            {
                var teamIds = groupTeams.Where(gt => gt.TournamentGroupId == g.Id).Select(gt => gt.TeamId).Distinct().ToList();
                buckets.Add((g.Id, g.GroupName, g.TournamentRoundId, g.QualificationCount > 0 ? g.QualificationCount : defaultQualCount, teamIds));
            }
        }
        else
        {
            var allTeamIds = tournamentTeams
                .Union(matches.SelectMany(m => new[] { m.TeamAId, m.TeamBId }))
                .Distinct()
                .ToList();
            buckets.Add((null, "Overall Standings", null, defaultQualCount, allTeamIds));
        }

        var response = new List<GroupPointsTableDto>();

        foreach (var (groupId, groupName, roundId, qualCount, teamIds) in buckets)
        {
            var bucketMatches = groupId.HasValue
                ? matches.Where(m => m.TournamentGroupId == groupId.Value || (m.TournamentGroupId == null && teamIds.Contains(m.TeamAId) && teamIds.Contains(m.TeamBId))).ToList()
                : matches;

            var statsList = new List<TeamStandingCalc>();
            foreach (var teamId in teamIds)
            {
                var calc = new TeamStandingCalc { TeamId = teamId };
                var teamMatches = bucketMatches.Where(m => m.TeamAId == teamId || m.TeamBId == teamId).ToList();

                foreach (var m in teamMatches)
                {
                    var res = results.FirstOrDefault(r => r.MatchId == m.Id);
                    if (res is null) continue;

                    calc.Played++;
                    string rt = res.ResultType.Trim().ToLowerInvariant();
                    if (rt is "tie" or "tied" or "draw")
                    {
                        calc.Tied++;
                        calc.Points += ptsTie;
                        calc.Form.Add("T");
                    }
                    else if (rt is "noresult" or "no result" or "nr")
                    {
                        calc.NoResult++;
                        calc.Points += ptsNR;
                        calc.Form.Add("NR");
                    }
                    else if (rt is "abandoned" or "cancelled")
                    {
                        calc.NoResult++;
                        calc.Points += ptsAbandoned;
                        calc.Form.Add("NR");
                    }
                    else if (res.WinnerTeamId == teamId)
                    {
                        calc.Won++;
                        calc.Points += ptsWin;
                        calc.Form.Add("W");
                    }
                    else if (res.WinnerTeamId.HasValue)
                    {
                        calc.Lost++;
                        calc.Points += ptsLoss;
                        calc.Form.Add("L");
                    }

                    // NRR calculation (all-out counts as full match overs per ICC rule)
                    var mInnings = allInnings.Where(i => i.MatchId == m.Id).ToList();
                    var batInn = mInnings.FirstOrDefault(i => i.BattingTeamId == teamId);
                    var bowlInn = mInnings.FirstOrDefault(i => i.BowlingTeamId == teamId);

                    if (batInn is not null)
                    {
                        calc.RunsScored += batInn.TotalRuns;
                        calc.DecimalOversFaced += batInn.TotalWickets >= 10
                            ? m.TotalOvers
                            : CricketScoringMath.OversNotationToDecimalOvers(batInn.TotalOvers, ballsPerOver);
                    }

                    if (bowlInn is not null)
                    {
                        calc.RunsConceded += bowlInn.TotalRuns;
                        calc.DecimalOversBowled += bowlInn.TotalWickets >= 10
                            ? m.TotalOvers
                            : CricketScoringMath.OversNotationToDecimalOvers(bowlInn.TotalOvers, ballsPerOver);
                    }
                }

                decimal scoredRate = calc.DecimalOversFaced > 0 ? calc.RunsScored / calc.DecimalOversFaced : 0m;
                decimal concededRate = calc.DecimalOversBowled > 0 ? calc.RunsConceded / calc.DecimalOversBowled : 0m;
                calc.NetRunRate = Math.Round(scoredRate - concededRate, 3);
                statsList.Add(calc);
            }

            var ranked = ApplyTieBreakers(statsList, tieBreakerOrder);
            var groupDto = new GroupPointsTableDto { GroupId = groupId, GroupName = groupName };

            for (int i = 0; i < ranked.Count; i++)
            {
                var c = ranked[i];
                int rank = i + 1;
                bool isQualified = rank <= qualCount && c.Played > 0;
                string formGuide = string.Join("-", c.Form.TakeLast(5));

                var row = existingRows.FirstOrDefault(r => r.TournamentGroupId == groupId && r.TeamId == c.TeamId);
                if (row is null)
                {
                    row = new TournamentPointsTableEntity(tournamentId, groupId, roundId, c.TeamId);
                    row.UpdateStanding(
                        c.Played, c.Won, c.Lost, c.Tied, c.NoResult, c.Points,
                        c.RunsScored, Math.Round(c.DecimalOversFaced, 2),
                        c.RunsConceded, Math.Round(c.DecimalOversBowled, 2),
                        c.NetRunRate, rank, isQualified, formGuide);
                    await _pointsTableRepo.AddAsync(row, cancellationToken);
                    existingRows.Add(row);
                }
                else
                {
                    row.UpdateStanding(
                        c.Played, c.Won, c.Lost, c.Tied, c.NoResult, c.Points,
                        c.RunsScored, Math.Round(c.DecimalOversFaced, 2),
                        c.RunsConceded, Math.Round(c.DecimalOversBowled, 2),
                        c.NetRunRate, rank, isQualified, formGuide);
                    await _pointsTableRepo.UpdateAsync(row, cancellationToken);
                }

                groupDto.Standings.Add(new TournamentPointsTableDto
                {
                    Id = row.Id,
                    TournamentId = tournamentId,
                    TournamentGroupId = groupId,
                    GroupName = groupName,
                    TournamentRoundId = roundId,
                    TeamId = c.TeamId,
                    TeamName = teams.TryGetValue(c.TeamId, out var tn) ? tn : string.Empty,
                    MatchesPlayed = c.Played,
                    Won = c.Won,
                    Lost = c.Lost,
                    Tied = c.Tied,
                    NoResult = c.NoResult,
                    Points = c.Points,
                    RunsScored = c.RunsScored,
                    OversFaced = Math.Round(c.DecimalOversFaced, 2),
                    RunsConceded = c.RunsConceded,
                    OversBowled = Math.Round(c.DecimalOversBowled, 2),
                    NetRunRate = c.NetRunRate,
                    Rank = rank,
                    IsQualified = isQualified,
                    FormGuide = formGuide,
                    LastCalculatedOn = row.LastCalculatedOn
                });
            }

            response.Add(groupDto);
        }

        return response;
    }

    public async Task<List<GroupPointsTableDto>> GetPointsTableAsync(Guid tournamentId, Guid? groupId = null, CancellationToken cancellationToken = default)
    {
        var rows = (await _pointsTableRepo.ListAsync(cancellationToken))
            .Where(r => !r.Deleted && r.TournamentId == tournamentId)
            .Where(r => !groupId.HasValue || r.TournamentGroupId == groupId.Value)
            .ToList();

        if (rows.Count == 0)
        {
            var recalculated = await RecalculateAsync(tournamentId, cancellationToken);
            return groupId.HasValue ? recalculated.Where(g => g.GroupId == groupId.Value).ToList() : recalculated;
        }

        var teams = (await _teamRepo.ListAsync(cancellationToken))
            .Where(t => !t.Deleted)
            .ToDictionary(t => t.Id, t => t.Name);

        var groups = (await _groupRepo.ListAsync(cancellationToken))
            .Where(g => !g.Deleted && g.TournamentId == tournamentId)
            .ToDictionary(g => g.Id, g => g.GroupName);

        return rows
            .GroupBy(r => r.TournamentGroupId)
            .Select(g => new GroupPointsTableDto
            {
                GroupId = g.Key,
                GroupName = g.Key.HasValue && groups.TryGetValue(g.Key.Value, out var gn) ? gn : "Overall Standings",
                Standings = g.OrderBy(r => r.Rank).Select(r => new TournamentPointsTableDto
                {
                    Id = r.Id,
                    TournamentId = r.TournamentId,
                    TournamentGroupId = r.TournamentGroupId,
                    GroupName = r.TournamentGroupId.HasValue && groups.TryGetValue(r.TournamentGroupId.Value, out var gn2) ? gn2 : "Overall Standings",
                    TournamentRoundId = r.TournamentRoundId,
                    TeamId = r.TeamId,
                    TeamName = teams.TryGetValue(r.TeamId, out var tn) ? tn : string.Empty,
                    MatchesPlayed = r.MatchesPlayed,
                    Won = r.Won,
                    Lost = r.Lost,
                    Tied = r.Tied,
                    NoResult = r.NoResult,
                    Points = r.Points,
                    RunsScored = r.RunsScored,
                    OversFaced = r.OversFaced,
                    RunsConceded = r.RunsConceded,
                    OversBowled = r.OversBowled,
                    NetRunRate = r.NetRunRate,
                    Rank = r.Rank,
                    IsQualified = r.IsQualified,
                    FormGuide = r.FormGuide,
                    LastCalculatedOn = r.LastCalculatedOn
                }).ToList()
            })
            .ToList();
    }

    private static List<TeamStandingCalc> ApplyTieBreakers(List<TeamStandingCalc> list, string tieBreakerOrder)
    {
        var keys = tieBreakerOrder.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        IOrderedEnumerable<TeamStandingCalc>? ordered = null;

        foreach (string key in keys)
        {
            Func<TeamStandingCalc, decimal> selector = key.ToLowerInvariant() switch
            {
                "points" => x => x.Points,
                "netrunrate" or "nrr" => x => x.NetRunRate,
                "wins" or "won" => x => x.Won,
                "runsscored" => x => x.RunsScored,
                _ => x => x.Points
            };

            ordered = ordered is null ? list.OrderByDescending(selector) : ordered.ThenByDescending(selector);
        }

        return (ordered ?? list.OrderByDescending(x => x.Points).ThenByDescending(x => x.NetRunRate)).ToList();
    }

    private sealed class TeamStandingCalc
    {
        public Guid TeamId { get; set; }
        public int Played { get; set; }
        public int Won { get; set; }
        public int Lost { get; set; }
        public int Tied { get; set; }
        public int NoResult { get; set; }
        public decimal Points { get; set; }
        public int RunsScored { get; set; }
        public decimal DecimalOversFaced { get; set; }
        public int RunsConceded { get; set; }
        public decimal DecimalOversBowled { get; set; }
        public decimal NetRunRate { get; set; }
        public List<string> Form { get; } = new();
    }
}
