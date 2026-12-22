
using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;

namespace FSH.WebApi.Application.Cricket.MatchPlayingXI;

public class DeleteMatchPlayingXIRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteMatchPlayingXIRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteMatchPlayingXIRequestHandler
    : IRequestHandler<DeleteMatchPlayingXIRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchPlayingXIEntity> _repository;

    public DeleteMatchPlayingXIRequestHandler(
        IRepositoryWithEvents<MatchPlayingXIEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        DeleteMatchPlayingXIRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = entity ?? throw new NotFoundException(
            $"Match Playing XI {request.Id} Not Found.");

        if (entity.Deleted)
        {
            throw new NotFoundException(
                $"Match Playing XI {request.Id} Not Found.");
        }

        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(entity, cancellationToken);

        return request.Id;
    }
}
