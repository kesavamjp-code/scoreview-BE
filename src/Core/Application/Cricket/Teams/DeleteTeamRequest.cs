
using FSH.WebApi.Domain.Cricket.Teams;

namespace FSH.WebApi.Application.Cricket.Teams;

public class DeleteTeamRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteTeamRequest(Guid id) => Id = id;
}

public class DeleteTeamRequestHandler
    : IRequestHandler<DeleteTeamRequest, Guid>
{
    private readonly IRepositoryWithEvents<Team> _repository;
    private readonly IStringLocalizer _t;

    public DeleteTeamRequestHandler(
        IRepositoryWithEvents<Team> repository,
        IStringLocalizer<DeleteTeamRequestHandler> localizer)
    {
        _repository = repository;
        _t = localizer;
    }

    public async Task<Guid> Handle(
        DeleteTeamRequest request,
        CancellationToken cancellationToken)
    {
        var team = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = team
            ?? throw new NotFoundException(
                _t["Team {0} Not Found.", request.Id]);

        if (team.Deleted)
        {
            throw new NotFoundException(
                _t["Team {0} Not Found.", request.Id]);
        }

        team.Deleted = true;
        team.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(team, cancellationToken);

        return team.Id;
    }
}
