using FSH.WebApi.Domain.Cricket.Tournament;

namespace FSH.WebApi.Application.Cricket.Tournaments;

public class DeleteTournamentRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteTournamentRequest(Guid id) => Id = id;
}

public class DeleteTournamentRequestHandler
    : IRequestHandler<DeleteTournamentRequest, Guid>
{
    private readonly IRepositoryWithEvents<Tournament> _repository;
    private readonly IStringLocalizer _t;
    private readonly ICurrentUser _currentUser;

    public DeleteTournamentRequestHandler(
        IRepositoryWithEvents<Tournament> repository,
        IStringLocalizer<DeleteTournamentRequestHandler> localizer,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _t = localizer;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(
        DeleteTournamentRequest request,
        CancellationToken cancellationToken)
    {
        var tournament = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = tournament
            ?? throw new NotFoundException(
                _t["Tournament {0} Not Found.", request.Id]);

        if (tournament.Deleted)
        {
            throw new NotFoundException(
                _t["Tournament {0} Not Found.", request.Id]);
        }

        if (tournament.OrganizerId != _currentUser.GetUserId().ToString())
        {
            throw new ForbiddenException(
                "You are not authorized to delete this tournament.");
        }

        tournament.Deleted = true;
        tournament.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(
            tournament,
            cancellationToken);

        return tournament.Id;
    }
}
