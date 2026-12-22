using MatchOfficialEntity = FSH.WebApi.Domain.Cricket.MatchOfficials.MatchOfficial;

namespace FSH.WebApi.Application.Cricket.MatchOfficials;

public class DeleteMatchOfficialRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteMatchOfficialRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteMatchOfficialRequestHandler : IRequestHandler<DeleteMatchOfficialRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchOfficialEntity> _repository;

    public DeleteMatchOfficialRequestHandler(IRepositoryWithEvents<MatchOfficialEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(DeleteMatchOfficialRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException("Match Official not found.");

        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(entity, cancellationToken);

        return request.Id;
    }
}