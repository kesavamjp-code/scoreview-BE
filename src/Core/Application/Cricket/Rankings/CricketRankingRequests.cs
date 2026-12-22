using FSH.WebApi.Domain.Cricket.Rankings;

namespace FSH.WebApi.Application.Cricket.Rankings;

// ==================== RANKING POINTS CONFIG CRUD ====================
public class CreateRankingPointsConfigRequest : IRequest<Guid>
{
    public Guid? TournamentId { get; set; }
    public string Format { get; set; } = "Overall";
    public decimal PointsPerRun { get; set; } = 1m;
    public decimal PointsPerFour { get; set; } = 1m;
    public decimal PointsPerSix { get; set; } = 2m;
    public decimal ThirtyRunBonus { get; set; } = 4m;
    public decimal FiftyRunBonus { get; set; } = 8m;
    public decimal HundredRunBonus { get; set; } = 16m;
    public decimal DuckPenalty { get; set; } = -2m;
    public decimal StrikeRateBonusHigh { get; set; } = 4m;
    public decimal StrikeRateHighThreshold { get; set; } = 150m;
    public decimal StrikeRatePenaltyLow { get; set; } = -2m;
    public decimal StrikeRateLowThreshold { get; set; } = 80m;
    public int MinBallsForStrikeRate { get; set; } = 10;
    public decimal PointsPerWicket { get; set; } = 25m;
    public decimal PointsPerMaidenOver { get; set; } = 8m;
    public decimal ThreeWicketBonus { get; set; } = 4m;
    public decimal FourWicketBonus { get; set; } = 8m;
    public decimal FiveWicketBonus { get; set; } = 16m;
    public decimal EconomyBonusGood { get; set; } = 4m;
    public decimal EconomyGoodThreshold { get; set; } = 6m;
    public decimal EconomyPenaltyHigh { get; set; } = -2m;
    public decimal EconomyHighThreshold { get; set; } = 10m;
    public decimal MinOversForEconomy { get; set; } = 2m;
    public decimal PointsPerCatch { get; set; } = 8m;
    public decimal PointsPerRunOut { get; set; } = 12m;
    public decimal PointsPerStumping { get; set; } = 12m;
    public decimal TeamPointsForWin { get; set; } = 10m;
    public decimal TeamPointsForLoss { get; set; }
    public decimal TeamPointsForTie { get; set; } = 5m;
    public decimal TeamPointsForNoResult { get; set; } = 3m;
    public decimal FormatMultiplier { get; set; } = 1m;
}

public class UpdateRankingPointsConfigRequest : CreateRankingPointsConfigRequest
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DeleteRankingPointsConfigRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteRankingPointsConfigRequest(Guid id) => Id = id;
}

public class GetRankingPointsConfigsRequest : IRequest<List<RankingPointsConfigDto>>
{
    public Guid? TournamentId { get; set; }
    public string? Format { get; set; }

    public GetRankingPointsConfigsRequest(Guid? tournamentId = null, string? format = null)
    {
        TournamentId = tournamentId;
        Format = format;
    }
}

public class RankingPointsConfigHandlers :
    IRequestHandler<CreateRankingPointsConfigRequest, Guid>,
    IRequestHandler<UpdateRankingPointsConfigRequest, Guid>,
    IRequestHandler<DeleteRankingPointsConfigRequest, Guid>,
    IRequestHandler<GetRankingPointsConfigsRequest, List<RankingPointsConfigDto>>
{
    private readonly IRepositoryWithEvents<RankingPointsConfig> _repo;
    public RankingPointsConfigHandlers(IRepositoryWithEvents<RankingPointsConfig> repo) => _repo = repo;

    public async Task<Guid> Handle(CreateRankingPointsConfigRequest r, CancellationToken ct)
    {
        var e = new RankingPointsConfig(
            r.TournamentId, r.Format,
            r.PointsPerRun, r.PointsPerFour, r.PointsPerSix,
            r.ThirtyRunBonus, r.FiftyRunBonus, r.HundredRunBonus, r.DuckPenalty,
            r.StrikeRateBonusHigh, r.StrikeRateHighThreshold,
            r.StrikeRatePenaltyLow, r.StrikeRateLowThreshold, r.MinBallsForStrikeRate,
            r.PointsPerWicket, r.PointsPerMaidenOver,
            r.ThreeWicketBonus, r.FourWicketBonus, r.FiveWicketBonus,
            r.EconomyBonusGood, r.EconomyGoodThreshold,
            r.EconomyPenaltyHigh, r.EconomyHighThreshold, r.MinOversForEconomy,
            r.PointsPerCatch, r.PointsPerRunOut, r.PointsPerStumping,
            r.TeamPointsForWin, r.TeamPointsForLoss, r.TeamPointsForTie, r.TeamPointsForNoResult,
            r.FormatMultiplier);
        await _repo.AddAsync(e, ct);
        return e.Id;
    }

    public async Task<Guid> Handle(UpdateRankingPointsConfigRequest r, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"RankingPointsConfig {r.Id} not found.");
        e.Update(
            r.Format,
            r.PointsPerRun, r.PointsPerFour, r.PointsPerSix,
            r.ThirtyRunBonus, r.FiftyRunBonus, r.HundredRunBonus, r.DuckPenalty,
            r.StrikeRateBonusHigh, r.StrikeRateHighThreshold,
            r.StrikeRatePenaltyLow, r.StrikeRateLowThreshold, r.MinBallsForStrikeRate,
            r.PointsPerWicket, r.PointsPerMaidenOver,
            r.ThreeWicketBonus, r.FourWicketBonus, r.FiveWicketBonus,
            r.EconomyBonusGood, r.EconomyGoodThreshold,
            r.EconomyPenaltyHigh, r.EconomyHighThreshold, r.MinOversForEconomy,
            r.PointsPerCatch, r.PointsPerRunOut, r.PointsPerStumping,
            r.TeamPointsForWin, r.TeamPointsForLoss, r.TeamPointsForTie, r.TeamPointsForNoResult,
            r.FormatMultiplier, r.IsActive);
        await _repo.UpdateAsync(e, ct);
        return e.Id;
    }

    public async Task<Guid> Handle(DeleteRankingPointsConfigRequest r, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"RankingPointsConfig {r.Id} not found.");
        e.Deleted = true;
        e.DeletedOn = DateTime.UtcNow;
        await _repo.UpdateAsync(e, ct);
        return e.Id;
    }

    public async Task<List<RankingPointsConfigDto>> Handle(GetRankingPointsConfigsRequest r, CancellationToken ct) =>
        (await _repo.ListAsync(ct))
            .Where(x => !x.Deleted)
            .Where(x => !r.TournamentId.HasValue || x.TournamentId == r.TournamentId.Value)
            .Where(x => string.IsNullOrWhiteSpace(r.Format) || string.Equals(x.Format, r.Format, StringComparison.OrdinalIgnoreCase))
            .Select(x => new RankingPointsConfigDto
            {
                Id = x.Id,
                TournamentId = x.TournamentId,
                Format = x.Format,
                PointsPerRun = x.PointsPerRun,
                PointsPerFour = x.PointsPerFour,
                PointsPerSix = x.PointsPerSix,
                ThirtyRunBonus = x.ThirtyRunBonus,
                FiftyRunBonus = x.FiftyRunBonus,
                HundredRunBonus = x.HundredRunBonus,
                DuckPenalty = x.DuckPenalty,
                StrikeRateBonusHigh = x.StrikeRateBonusHigh,
                StrikeRateHighThreshold = x.StrikeRateHighThreshold,
                StrikeRatePenaltyLow = x.StrikeRatePenaltyLow,
                StrikeRateLowThreshold = x.StrikeRateLowThreshold,
                MinBallsForStrikeRate = x.MinBallsForStrikeRate,
                PointsPerWicket = x.PointsPerWicket,
                PointsPerMaidenOver = x.PointsPerMaidenOver,
                ThreeWicketBonus = x.ThreeWicketBonus,
                FourWicketBonus = x.FourWicketBonus,
                FiveWicketBonus = x.FiveWicketBonus,
                EconomyBonusGood = x.EconomyBonusGood,
                EconomyGoodThreshold = x.EconomyGoodThreshold,
                EconomyPenaltyHigh = x.EconomyPenaltyHigh,
                EconomyHighThreshold = x.EconomyHighThreshold,
                MinOversForEconomy = x.MinOversForEconomy,
                PointsPerCatch = x.PointsPerCatch,
                PointsPerRunOut = x.PointsPerRunOut,
                PointsPerStumping = x.PointsPerStumping,
                TeamPointsForWin = x.TeamPointsForWin,
                TeamPointsForLoss = x.TeamPointsForLoss,
                TeamPointsForTie = x.TeamPointsForTie,
                TeamPointsForNoResult = x.TeamPointsForNoResult,
                FormatMultiplier = x.FormatMultiplier,
                IsActive = x.IsActive
            })
            .ToList();
}

// ==================== RANKING QUERIES & RECALCULATION ====================
public class RecalculateMatchRankingsRequest : IRequest<MatchPlayerRankingsDto>
{
    public Guid MatchId { get; set; }
    public RecalculateMatchRankingsRequest(Guid matchId) => MatchId = matchId;
}

public class RecalculateTournamentRankingsRequest : IRequest<TournamentAwardsRankingDto>
{
    public Guid TournamentId { get; set; }
    public int Top { get; set; } = 10;
    public RecalculateTournamentRankingsRequest(Guid tournamentId, int top = 10)
    {
        TournamentId = tournamentId;
        Top = top;
    }
}

public class GetMatchRankingsRequest : IRequest<MatchPlayerRankingsDto>
{
    public Guid MatchId { get; set; }
    public GetMatchRankingsRequest(Guid matchId) => MatchId = matchId;
}

public class GetTournamentRankingsRequest : IRequest<TournamentAwardsRankingDto>
{
    public Guid TournamentId { get; set; }
    public int Top { get; set; } = 10;
    public GetTournamentRankingsRequest(Guid tournamentId, int top = 10)
    {
        TournamentId = tournamentId;
        Top = top;
    }
}

public class GetPlayerRankingsRequest : IRequest<PlayerGlobalRankingsDto>
{
    public string? Format { get; set; }
    public int Top { get; set; } = 50;
    public GetPlayerRankingsRequest(string? format = null, int top = 50)
    {
        Format = format;
        Top = top;
    }
}

public class GetTeamRankingsRequest : IRequest<TeamRankingsResponseDto>
{
    public string? Format { get; set; }
    public Guid? TournamentId { get; set; }
    public int Top { get; set; } = 50;
    public GetTeamRankingsRequest(string? format = null, Guid? tournamentId = null, int top = 50)
    {
        Format = format;
        TournamentId = tournamentId;
        Top = top;
    }
}

public class CricketRankingHandlers :
    IRequestHandler<RecalculateMatchRankingsRequest, MatchPlayerRankingsDto>,
    IRequestHandler<RecalculateTournamentRankingsRequest, TournamentAwardsRankingDto>,
    IRequestHandler<GetMatchRankingsRequest, MatchPlayerRankingsDto>,
    IRequestHandler<GetTournamentRankingsRequest, TournamentAwardsRankingDto>,
    IRequestHandler<GetPlayerRankingsRequest, PlayerGlobalRankingsDto>,
    IRequestHandler<GetTeamRankingsRequest, TeamRankingsResponseDto>
{
    private readonly ICricketRankingService _service;
    public CricketRankingHandlers(ICricketRankingService service) => _service = service;

    public Task<MatchPlayerRankingsDto> Handle(RecalculateMatchRankingsRequest r, CancellationToken ct) =>
        _service.RecalculateMatchAsync(r.MatchId, ct);

    public Task<TournamentAwardsRankingDto> Handle(RecalculateTournamentRankingsRequest r, CancellationToken ct) =>
        _service.RecalculateTournamentAsync(r.TournamentId, r.Top, ct);

    public Task<MatchPlayerRankingsDto> Handle(GetMatchRankingsRequest r, CancellationToken ct) =>
        _service.GetMatchRankingsAsync(r.MatchId, ct);

    public Task<TournamentAwardsRankingDto> Handle(GetTournamentRankingsRequest r, CancellationToken ct) =>
        _service.GetTournamentRankingsAsync(r.TournamentId, r.Top, ct);

    public Task<PlayerGlobalRankingsDto> Handle(GetPlayerRankingsRequest r, CancellationToken ct) =>
        _service.GetPlayerRankingsAsync(r.Format, r.Top, ct);

    public Task<TeamRankingsResponseDto> Handle(GetTeamRankingsRequest r, CancellationToken ct) =>
        _service.GetTeamRankingsAsync(r.Format, r.TournamentId, r.Top, ct);
}
