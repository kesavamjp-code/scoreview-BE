
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;
using FSH.WebApi.Domain.Cricket.TournamentTeams;

namespace FSH.WebApi.Application.Cricket.TournamentTeams;

public class CreateTournamentTeamRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }

    public Guid TeamId { get; set; }
}

public class CreateTournamentTeamRequestValidator : CustomValidator<CreateTournamentTeamRequest>
{
    public CreateTournamentTeamRequestValidator()
    {
        RuleFor(p => p.TournamentId)
            .NotEmpty();

        RuleFor(p => p.TeamId)
            .NotEmpty();
    }
}

public class CreateTournamentTeamRequestHandler : IRequestHandler<CreateTournamentTeamRequest, Guid>
{
    private readonly IRepository<Tournament> _tournamentRepository;
    private readonly IRepository<Team> _teamRepository;
    private readonly IRepository<TournamentTeam> _tournamentTeamRepository;
    private readonly IRepositoryWithEvents<TournamentTeam> _repository;

    public CreateTournamentTeamRequestHandler(
        IRepository<Tournament> tournamentRepository,
        IRepository<Team> teamRepository,
        IRepository<TournamentTeam> tournamentTeamRepository,
        IRepositoryWithEvents<TournamentTeam> repository)
    {
        _tournamentRepository = tournamentRepository;
        _teamRepository = teamRepository;
        _tournamentTeamRepository = tournamentTeamRepository;
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateTournamentTeamRequest request,
        CancellationToken cancellationToken)
    {
        var tournament = await _tournamentRepository.GetByIdAsync(
            request.TournamentId,
            cancellationToken);

        if (tournament is null || tournament.Deleted)
        {
            throw new NotFoundException("Tournament not found.");
        }

        var team = await _teamRepository.GetByIdAsync(
            request.TeamId,
            cancellationToken);

        if (team is null || team.Deleted)
        {
            throw new NotFoundException("Team not found.");
        }

        var existingRegistration = await _tournamentTeamRepository.FirstOrDefaultAsync(
            new TournamentTeamByTournamentAndTeamSpec(
                request.TournamentId,
                request.TeamId),
            cancellationToken);

        if (existingRegistration is not null)
        {
            throw new InvalidOperationException(
                "This team is already registered in the tournament.");
        }

        var tournamentTeam = new TournamentTeam(
            request.TournamentId,
            request.TeamId);

        await _repository.AddAsync(tournamentTeam, cancellationToken);

        return tournamentTeam.Id;
    }
}

public class TournamentTeamByTournamentAndTeamSpec : Specification<TournamentTeam>, ISingleResultSpecification
{
    public TournamentTeamByTournamentAndTeamSpec(Guid tournamentId, Guid teamId)
    {
        Query
            .Where(t =>
                t.TournamentId == tournamentId &&
                t.TeamId == teamId &&
                !t.Deleted);
    }
}
