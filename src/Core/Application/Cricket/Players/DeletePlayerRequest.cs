using FSH.WebApi.Domain.Cricket.Players;

namespace FSH.WebApi.Application.Cricket.Players;

public class DeletePlayerRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeletePlayerRequest(Guid id)
    {
        Id = id;
    }
}

public class DeletePlayerRequestHandler : IRequestHandler<DeletePlayerRequest, Guid>
{
    private readonly IRepositoryWithEvents<Player> _repository;
    private readonly IStringLocalizer<DeletePlayerRequestHandler> _localizer;

    public DeletePlayerRequestHandler(
        IRepositoryWithEvents<Player> repository,
        IStringLocalizer<DeletePlayerRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<Guid> Handle(
        DeletePlayerRequest request,
        CancellationToken cancellationToken)
    {
        var player = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = player ?? throw new NotFoundException(
            _localizer["Player not found."]);

        if (player.Deleted)
        {
            throw new NotFoundException(_localizer["Player not found."]);
        }

        player.Deleted = true;
        player.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(player, cancellationToken);

        return request.Id;
    }
}