namespace FSH.WebApi.Domain.Cricket.TournamentRules;

public class TournamentRules : AuditableEntity, IAggregateRoot
{
    public Guid TournamentId { get; private set; }
    public string Format { get; private set; } = "T20";
    public int OversPerInnings { get; private set; } = 20;
    public int MaxOversPerBowler { get; private set; } = 4;
    public int PowerplayOvers { get; private set; } = 6;
    public int BallsPerOver { get; private set; } = 6;
    public int MinPlayersPerTeam { get; private set; } = 11;
    public int MaxPlayersPerTeam { get; private set; } = 15;
    public int MaxPlayingXI { get; private set; } = 11;
    public int? MaxForeignPlayers { get; private set; }
    public bool AllowSuperOver { get; private set; } = true;
    public bool AllowDls { get; private set; }
    public int WideBallRuns { get; private set; } = 1;
    public int NoBallRuns { get; private set; } = 1;
    public bool FreeHitOnNoBall { get; private set; } = true;
    public string? WinByTieBreakerRule { get; private set; }
    public string? QualificationRule { get; private set; }
    public string? CustomRulesJson { get; private set; }
    public string? RulesDescription { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool Deleted { get; set; }

    private TournamentRules()
    {
    }

    public TournamentRules(
        Guid tournamentId,
        string format,
        int oversPerInnings,
        int maxOversPerBowler,
        int powerplayOvers,
        int ballsPerOver,
        int minPlayersPerTeam,
        int maxPlayersPerTeam,
        int maxPlayingXI,
        int? maxForeignPlayers,
        bool allowSuperOver,
        bool allowDls,
        int wideBallRuns,
        int noBallRuns,
        bool freeHitOnNoBall,
        string? winByTieBreakerRule,
        string? qualificationRule,
        string? customRulesJson,
        string? rulesDescription)
    {
        TournamentId = tournamentId;
        Format = string.IsNullOrWhiteSpace(format) ? "T20" : format;
        OversPerInnings = oversPerInnings;
        MaxOversPerBowler = maxOversPerBowler;
        PowerplayOvers = powerplayOvers;
        BallsPerOver = ballsPerOver > 0 ? ballsPerOver : 6;
        MinPlayersPerTeam = minPlayersPerTeam;
        MaxPlayersPerTeam = maxPlayersPerTeam;
        MaxPlayingXI = maxPlayingXI;
        MaxForeignPlayers = maxForeignPlayers;
        AllowSuperOver = allowSuperOver;
        AllowDls = allowDls;
        WideBallRuns = wideBallRuns;
        NoBallRuns = noBallRuns;
        FreeHitOnNoBall = freeHitOnNoBall;
        WinByTieBreakerRule = winByTieBreakerRule;
        QualificationRule = qualificationRule;
        CustomRulesJson = customRulesJson;
        RulesDescription = rulesDescription;
        IsActive = true;
    }

    public TournamentRules Update(
        string format,
        int oversPerInnings,
        int maxOversPerBowler,
        int powerplayOvers,
        int ballsPerOver,
        int minPlayersPerTeam,
        int maxPlayersPerTeam,
        int maxPlayingXI,
        int? maxForeignPlayers,
        bool allowSuperOver,
        bool allowDls,
        int wideBallRuns,
        int noBallRuns,
        bool freeHitOnNoBall,
        string? winByTieBreakerRule,
        string? qualificationRule,
        string? customRulesJson,
        string? rulesDescription)
    {
        Format = string.IsNullOrWhiteSpace(format) ? Format : format;
        OversPerInnings = oversPerInnings;
        MaxOversPerBowler = maxOversPerBowler;
        PowerplayOvers = powerplayOvers;
        BallsPerOver = ballsPerOver > 0 ? ballsPerOver : 6;
        MinPlayersPerTeam = minPlayersPerTeam;
        MaxPlayersPerTeam = maxPlayersPerTeam;
        MaxPlayingXI = maxPlayingXI;
        MaxForeignPlayers = maxForeignPlayers;
        AllowSuperOver = allowSuperOver;
        AllowDls = allowDls;
        WideBallRuns = wideBallRuns;
        NoBallRuns = noBallRuns;
        FreeHitOnNoBall = freeHitOnNoBall;
        WinByTieBreakerRule = winByTieBreakerRule;
        QualificationRule = qualificationRule;
        CustomRulesJson = customRulesJson;
        RulesDescription = rulesDescription;
        return this;
    }

    public TournamentRules ToggleActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }
}
