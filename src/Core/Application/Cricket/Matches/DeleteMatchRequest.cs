using FSH.WebApi.Domain.Cricket.Matches;

namespace FSH.WebApi.Application.Cricket.Matches;

public class DeleteMatchRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteMatchRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteMatchRequestHandler
    : IRequestHandler<DeleteMatchRequest, Guid>
{
    private readonly IRepositoryWithEvents<Match> _repository;
    private readonly IStringLocalizer<DeleteMatchRequestHandler> _localizer;

    public DeleteMatchRequestHandler(
        IRepositoryWithEvents<Match> repository,
        IStringLocalizer<DeleteMatchRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<Guid> Handle(
        DeleteMatchRequest request,
        CancellationToken cancellationToken)
    {
        var match = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = match ?? throw new NotFoundException(
            _localizer["Match {0} Not Found.", request.Id]);

        if (match.Deleted)
        {
            throw new NotFoundException(
                _localizer["Match {0} Not Found.", request.Id]);
        }

        match.Deleted = true;
        match.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(match, cancellationToken);

        return request.Id;
    }
}