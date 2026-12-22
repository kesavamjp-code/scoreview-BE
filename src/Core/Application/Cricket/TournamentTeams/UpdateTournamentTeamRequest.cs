
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.Tournament;
using FSH.WebApi.Domain.Cricket.TournamentTeams;

namespace FSH.WebApi.Application.Cricket.TournamentTeams;

public class UpdateTournamentTeamRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public Guid TournamentId { get; set; }

    public Guid TeamId { get; set; }
}

public class UpdateTournamentTeamRequestValidator : CustomValidator<UpdateTournamentTeamRequest>
{
    public UpdateTournamentTeamRequestValidator()
    {
        RuleFor(p => p.Id).NotEmpty();
        RuleFor(p => p.TournamentId).NotEmpty();
        RuleFor(p => p.TeamId).NotEmpty();
    }
}

public class UpdateTournamentTeamRequestHandler : IRequestHandler<UpdateTournamentTeamRequest, Guid>
{
    private readonly IRepository<Tournament> _tournamentRepository;
    private readonly IRepository<Team> _teamRepository;
    private readonly IRepository<TournamentTeam> _tournamentTeamRepository;
    private readonly IRepositoryWithEvents<TournamentTeam> _repository;

    public UpdateTournamentTeamRequestHandler(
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
        UpdateTournamentTeamRequest request,
        CancellationToken cancellationToken)
    {
        var registration = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (registration is null || registration.Deleted)
        {
            throw new NotFoundException("Tournament team registration not found.");
        }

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

        if (existingRegistration is not null && existingRegistration.Id != request.Id)
        {
            throw new InvalidOperationException(
                "This team is already registered in the tournament.");
        }

        registration.Update(request.TournamentId, request.TeamId);

        await _repository.UpdateAsync(registration, cancellationToken);

        return registration.Id;
    }
}
