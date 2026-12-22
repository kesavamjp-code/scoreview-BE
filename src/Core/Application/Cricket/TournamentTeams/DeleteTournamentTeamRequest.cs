
using FSH.WebApi.Domain.Cricket.TournamentTeams;

namespace FSH.WebApi.Application.Cricket.TournamentTeams;

public class DeleteTournamentTeamRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteTournamentTeamRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteTournamentTeamRequestHandler
    : IRequestHandler<DeleteTournamentTeamRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentTeam> _repository;
    private readonly IStringLocalizer<DeleteTournamentTeamRequestHandler> _localizer;

    public DeleteTournamentTeamRequestHandler(
        IRepositoryWithEvents<TournamentTeam> repository,
        IStringLocalizer<DeleteTournamentTeamRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<Guid> Handle(
        DeleteTournamentTeamRequest request,
        CancellationToken cancellationToken)
    {
        var tournamentTeam = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = tournamentTeam ?? throw new NotFoundException(
            _localizer["Tournament team registration not found."]);

        if (tournamentTeam.Deleted)
        {
            throw new NotFoundException(
                _localizer["Tournament team registration not found."]);
        }

        tournamentTeam.Deleted = true;
        tournamentTeam.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(tournamentTeam, cancellationToken);

        return request.Id;
    }
}
