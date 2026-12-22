
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;

namespace FSH.WebApi.Application.Cricket.MatchInnings;

public class DeleteMatchInningsRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteMatchInningsRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteMatchInningsRequestHandler : IRequestHandler<DeleteMatchInningsRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchInningsEntity> _repository;

    public DeleteMatchInningsRequestHandler(IRepositoryWithEvents<MatchInningsEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        DeleteMatchInningsRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException($"MatchInnings {request.Id} Not Found.");

        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(entity, cancellationToken);

        return request.Id;
    }
}
