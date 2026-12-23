using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.Tournament;
using FSH.WebApi.Domain.Cricket.Teams;

namespace FSH.WebApi.Application.Cricket.Matches;

public class UpdateMatchRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public Guid TournamentId { get; set; }

    public Guid? TournamentGroupId { get; set; }

    public Guid? TournamentRoundId { get; set; }

    public Guid GroundId { get; set; }

    public Guid TeamAId { get; set; }

    public Guid TeamBId { get; set; }

    public string MatchName { get; set; } = default!;

    public int MatchNumber { get; set; }

    public DateTime MatchDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public int TotalOvers { get; set; }

    public string? MatchStatus { get; set; }
}

public class UpdateMatchRequestValidator : CustomValidator<UpdateMatchRequest>
{
    private static readonly string[] AllowedStatuses =
    {
        "Scheduled",
        "Upcoming",
        "Live",
        "Innings Break",
        "Completed",
        "Abandoned"
    };

    public UpdateMatchRequestValidator()
    {
        RuleFor(m => m.Id).NotEmpty();
        RuleFor(m => m.TournamentId).NotEmpty();
        RuleFor(m => m.GroundId).NotEmpty();
        RuleFor(m => m.TeamAId).NotEmpty();
        RuleFor(m => m.TeamBId).NotEmpty();

        RuleFor(m => m.TeamAId)
            .NotEqual(m => m.TeamBId)
            .WithMessage("Team A and Team B must be different.");

        RuleFor(m => m.MatchName)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(m => m.MatchNumber).GreaterThan(0);

        RuleFor(m => m.TotalOvers)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);

        RuleFor(m => m.MatchStatus)
            .Must(status => string.IsNullOrWhiteSpace(status) || AllowedStatuses.Contains(status.Trim(), StringComparer.OrdinalIgnoreCase))
            .WithMessage($"MatchStatus must be one of: {string.Join(", ", AllowedStatuses)}.");
    }
}

public class UpdateMatchRequestHandler : IRequestHandler<UpdateMatchRequest, Guid>
{
    private readonly IRepository<Tournament> _tournamentRepository;
    private readonly IRepository<Team> _teamRepository;
    private readonly IRepositoryWithEvents<Match> _repository;

    public UpdateMatchRequestHandler(
        IRepository<Tournament> tournamentRepository,
        IRepository<Team> teamRepository,
        IRepositoryWithEvents<Match> repository)
    {
        _tournamentRepository = tournamentRepository;
        _teamRepository = teamRepository;
        _repository = repository;
    }

    public async Task<Guid> Handle(
        UpdateMatchRequest request,
        CancellationToken cancellationToken)
    {
        var match = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (match == null || match.Deleted)
        {
            throw new NotFoundException("Match not found.");
        }

        var tournament = await _tournamentRepository.GetByIdAsync(
            request.TournamentId,
            cancellationToken);

        if (tournament == null || tournament.Deleted)
        {
            throw new NotFoundException("Tournament not found.");
        }

        var teamA = await _teamRepository.GetByIdAsync(
            request.TeamAId,
            cancellationToken);

        if (teamA == null || teamA.Deleted)
        {
            throw new NotFoundException("Team A not found.");
        }

        var teamB = await _teamRepository.GetByIdAsync(
            request.TeamBId,
            cancellationToken);

        if (teamB == null || teamB.Deleted)
        {
            throw new NotFoundException("Team B not found.");
        }

        match.Update(
            request.TournamentId,
            request.GroundId,
            request.TeamAId,
            request.TeamBId,
            request.MatchName,
            request.MatchNumber,
            request.MatchDate,
            request.StartTime,
            request.TotalOvers,
            request.TournamentGroupId,
            request.TournamentRoundId);

        if (!string.IsNullOrWhiteSpace(request.MatchStatus))
        {
            match.UpdateStatus(NormalizeStatus(request.MatchStatus));
        }

        await _repository.UpdateAsync(match, cancellationToken);

        return match.Id;
    }

    private static string NormalizeStatus(string status)
    {
        return status.Trim().ToLowerInvariant() switch
        {
            "scheduled" => "Scheduled",
            "upcoming" => "Upcoming",
            "live" => "Live",
            "innings break" => "Innings Break",
            "completed" => "Completed",
            "abandoned" => "Abandoned",
            _ => status.Trim()
        };
    }
}