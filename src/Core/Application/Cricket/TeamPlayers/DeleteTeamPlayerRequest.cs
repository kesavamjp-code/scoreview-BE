using FSH.WebApi.Domain.Cricket.TeamPlayers;

namespace FSH.WebApi.Application.Cricket.TeamPlayers;

public class DeleteTeamPlayerRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteTeamPlayerRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteTeamPlayerRequestHandler
    : IRequestHandler<DeleteTeamPlayerRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamPlayer> _repository;
    private readonly IStringLocalizer<DeleteTeamPlayerRequestHandler> _localizer;

    public DeleteTeamPlayerRequestHandler(
        IRepositoryWithEvents<TeamPlayer> repository,
        IStringLocalizer<DeleteTeamPlayerRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<Guid> Handle(
        DeleteTeamPlayerRequest request,
        CancellationToken cancellationToken)
    {
        var teamPlayer = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = teamPlayer ?? throw new NotFoundException(
            _localizer["Team player registration not found."]);

        if (teamPlayer.Deleted)
        {
            throw new NotFoundException(
                _localizer["Team player registration not found."]);
        }

        teamPlayer.Deleted = true;
        teamPlayer.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(teamPlayer, cancellationToken);

        return request.Id;
    }
}