using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.Teams;
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;
using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;
using MatchTossEntity = FSH.WebApi.Domain.Cricket.MatchToss.MatchToss;
using TeamPlayerEntity = FSH.WebApi.Domain.Cricket.TeamPlayers.TeamPlayer;

namespace FSH.WebApi.Application.Cricket.Matches;

public class MatchSquadPlayerDto : IDto
{
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public string? PlayerRole { get; set; }
    public string? BattingStyle { get; set; }
    public string? BowlingStyle { get; set; }
    public string? ProfileImage { get; set; }
    public int JerseyNumber { get; set; }
}

public class MatchSquadsDto : IDto
{
    public Guid BattingTeamId { get; set; }
    public string BattingTeamName { get; set; } = string.Empty;
    public Guid BowlingTeamId { get; set; }
    public string BowlingTeamName { get; set; } = string.Empty;
    public List<MatchSquadPlayerDto> BattingSquad { get; set; } = new();
    public List<MatchSquadPlayerDto> BowlingSquad { get; set; } = new();
}

public class GetMatchSquadsRequest : IRequest<MatchSquadsDto>
{
    public Guid MatchId { get; set; }

    public GetMatchSquadsRequest(Guid matchId) => MatchId = matchId;
}

public class GetMatchSquadsRequestHandler : IRequestHandler<GetMatchSquadsRequest, MatchSquadsDto>
{
    private readonly IReadRepository<Match> _matchRepository;
    private readonly IReadRepository<Team> _teamRepository;
    private readonly IReadRepository<Player> _playerRepository;
    private readonly IReadRepository<MatchInningsEntity> _inningsRepository;
    private readonly IReadRepository<MatchTossEntity> _tossRepository;
    private readonly IReadRepository<MatchPlayingXIEntity> _playingXiRepository;
    private readonly IReadRepository<TeamPlayerEntity> _teamPlayerRepository;

    public GetMatchSquadsRequestHandler(
        IReadRepository<Match> matchRepository,
        IReadRepository<Team> teamRepository,
        IReadRepository<Player> playerRepository,
        IReadRepository<MatchInningsEntity> inningsRepository,
        IReadRepository<MatchTossEntity> tossRepository,
        IReadRepository<MatchPlayingXIEntity> playingXiRepository,
        IReadRepository<TeamPlayerEntity> teamPlayerRepository)
    {
        _matchRepository = matchRepository;
        _teamRepository = teamRepository;
        _playerRepository = playerRepository;
        _inningsRepository = inningsRepository;
        _tossRepository = tossRepository;
        _playingXiRepository = playingXiRepository;
        _teamPlayerRepository = teamPlayerRepository;
    }

    public async Task<MatchSquadsDto> Handle(GetMatchSquadsRequest request, CancellationToken cancellationToken)
    {
        var match = await _matchRepository.GetByIdAsync(request.MatchId, cancellationToken);
        if (match is null || match.Deleted)
        {
            throw new NotFoundException($"Match {request.MatchId} not found.");
        }

        var teams = (await _teamRepository.ListAsync(cancellationToken))
            .Where(t => !t.Deleted)
            .ToDictionary(t => t.Id, t => t.Name);

        var players = (await _playerRepository.ListAsync(cancellationToken))
            .Where(p => !p.Deleted)
            .ToDictionary(p => p.Id);

        var inningsList = (await _inningsRepository.ListAsync(cancellationToken))
            .Where(i => !i.Deleted && i.MatchId == match.Id)
            .OrderByDescending(i => i.InningsNumber)
            .ToList();

        var toss = (await _tossRepository.ListAsync(cancellationToken))
            .FirstOrDefault(t => !t.Deleted && t.MatchId == match.Id);

        Guid battingTeamId;
        Guid bowlingTeamId;

        if (inningsList.Count > 0)
        {
            var latest = inningsList[0];
            bool isInningsBreak = latest.InningsNumber == 1 &&
                (latest.IsCompleted || string.Equals(match.MatchStatus, "Innings Break", StringComparison.OrdinalIgnoreCase));

            if (isInningsBreak)
            {
                battingTeamId = latest.BowlingTeamId;
                bowlingTeamId = latest.BattingTeamId;
            }
            else
            {
                battingTeamId = latest.BattingTeamId;
                bowlingTeamId = latest.BowlingTeamId;
            }
        }
        else if (toss is not null)
        {
            battingTeamId = toss.BattingFirstTeamId ?? match.TeamAId;
            bowlingTeamId = toss.BowlingFirstTeamId ?? (battingTeamId == match.TeamAId ? match.TeamBId : match.TeamAId);
        }
        else
        {
            battingTeamId = match.TeamAId;
            bowlingTeamId = match.TeamBId;
        }

        var allPlayingXi = (await _playingXiRepository.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.MatchId == match.Id && !x.IsSubstitute)
            .ToList();

        var allTeamPlayers = (await _teamPlayerRepository.ListAsync(cancellationToken))
            .Where(tp => !tp.Deleted && (tp.TeamId == battingTeamId || tp.TeamId == bowlingTeamId))
            .ToList();

        List<MatchSquadPlayerDto> BuildSquad(Guid teamId)
        {
            var jerseyByPlayer = allTeamPlayers
                .Where(tp => tp.TeamId == teamId)
                .GroupBy(tp => tp.PlayerId)
                .ToDictionary(g => g.Key, g => g.First().JerseyNumber);

            var xi = allPlayingXi
                .Where(x => x.TeamId == teamId)
                .OrderBy(x => x.BattingOrder)
                .ToList();

            if (xi.Count > 0)
            {
                return xi
                    .Where(x => players.ContainsKey(x.PlayerId))
                    .Select(x =>
                    {
                        var p = players[x.PlayerId];
                        return new MatchSquadPlayerDto
                        {
                            PlayerId = p.Id,
                            PlayerName = p.PlayerName,
                            PlayerRole = p.PlayerRole,
                            BattingStyle = p.BattingStyle,
                            BowlingStyle = p.BowlingStyle,
                            ProfileImage = p.ProfileImage,
                            JerseyNumber = jerseyByPlayer.TryGetValue(p.Id, out var j) ? j : x.BattingOrder
                        };
                    })
                    .ToList();
            }

            return allTeamPlayers
                .Where(tp => tp.TeamId == teamId && players.ContainsKey(tp.PlayerId))
                .OrderBy(tp => tp.JerseyNumber)
                .Select(tp =>
                {
                    var p = players[tp.PlayerId];
                    return new MatchSquadPlayerDto
                    {
                        PlayerId = p.Id,
                        PlayerName = p.PlayerName,
                        PlayerRole = p.PlayerRole,
                        BattingStyle = p.BattingStyle,
                        BowlingStyle = p.BowlingStyle,
                        ProfileImage = p.ProfileImage,
                        JerseyNumber = tp.JerseyNumber
                    };
                })
                .ToList();
        }

        string TeamNameOf(Guid id) => teams.TryGetValue(id, out var name) ? name : string.Empty;

        return new MatchSquadsDto
        {
            BattingTeamId = battingTeamId,
            BattingTeamName = TeamNameOf(battingTeamId),
            BowlingTeamId = bowlingTeamId,
            BowlingTeamName = TeamNameOf(bowlingTeamId),
            BattingSquad = BuildSquad(battingTeamId),
            BowlingSquad = BuildSquad(bowlingTeamId)
        };
    }
}
