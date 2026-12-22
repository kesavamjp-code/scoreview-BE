namespace FSH.WebApi.Domain.Cricket.TournamentPointsConfig;

public class TournamentPointsConfig : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public decimal PointsForWin { get; private set; } = 2m;
    public decimal PointsForLoss { get; private set; }
    public decimal PointsForTie { get; private set; } = 1m;
    public decimal PointsForNoResult { get; private set; } = 1m;
    public decimal PointsForAbandoned { get; private set; } = 1m;
    public bool BonusPointEnabled { get; private set; }
    public decimal BonusPoints { get; private set; }
    public bool UseNetRunRate { get; private set; } = true;
    public string TieBreakerOrder { get; private set; } = "Points,NetRunRate,Wins";
    public int TeamsQualifyingPerGroup { get; private set; } = 2;
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentPointsConfig()
    {
    }

    public TournamentPointsConfig(
        Guid tournamentId,
        decimal pointsForWin,
        decimal pointsForLoss,
        decimal pointsForTie,
        decimal pointsForNoResult,
        decimal pointsForAbandoned,
        bool bonusPointEnabled,
        decimal bonusPoints,
        bool useNetRunRate,
        string? tieBreakerOrder,
        int teamsQualifyingPerGroup)
    {
        TournamentId = tournamentId;
        PointsForWin = pointsForWin;
        PointsForLoss = pointsForLoss;
        PointsForTie = pointsForTie;
        PointsForNoResult = pointsForNoResult;
        PointsForAbandoned = pointsForAbandoned;
        BonusPointEnabled = bonusPointEnabled;
        BonusPoints = bonusPoints;
        UseNetRunRate = useNetRunRate;
        TieBreakerOrder = string.IsNullOrWhiteSpace(tieBreakerOrder) ? "Points,NetRunRate,Wins" : tieBreakerOrder;
        TeamsQualifyingPerGroup = teamsQualifyingPerGroup > 0 ? teamsQualifyingPerGroup : 2;
        IsActive = true;
    }

    public TournamentPointsConfig Update(
        decimal pointsForWin,
        decimal pointsForLoss,
        decimal pointsForTie,
        decimal pointsForNoResult,
        decimal pointsForAbandoned,
        bool bonusPointEnabled,
        decimal bonusPoints,
        bool useNetRunRate,
        string? tieBreakerOrder,
        int teamsQualifyingPerGroup)
    {
        PointsForWin = pointsForWin;
        PointsForLoss = pointsForLoss;
        PointsForTie = pointsForTie;
        PointsForNoResult = pointsForNoResult;
        PointsForAbandoned = pointsForAbandoned;
        BonusPointEnabled = bonusPointEnabled;
        BonusPoints = bonusPoints;
        UseNetRunRate = useNetRunRate;
        TieBreakerOrder = string.IsNullOrWhiteSpace(tieBreakerOrder) ? TieBreakerOrder : tieBreakerOrder;
        TeamsQualifyingPerGroup = teamsQualifyingPerGroup > 0 ? teamsQualifyingPerGroup : TeamsQualifyingPerGroup;
        return this;
    }

    public TournamentPointsConfig ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
