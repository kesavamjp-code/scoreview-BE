
using FSH.WebApi.Application.Cricket.LiveScoring;
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;

namespace FSH.WebApi.Application.Cricket.BallByBall;

public class DeleteBallByBallRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteBallByBallRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteBallByBallRequestHandler : IRequestHandler<DeleteBallByBallRequest, Guid>
{
    private readonly IRepositoryWithEvents<BallByBallEntity> _repository;
    private readonly IMatchScoringService _scoringService;

    public DeleteBallByBallRequestHandler(
        IRepositoryWithEvents<BallByBallEntity> repository,
        IMatchScoringService scoringService)
    {
        _repository = repository;
        _scoringService = scoringService;
    }

    public async Task<Guid> Handle(
        DeleteBallByBallRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException($"BallByBall {request.Id} Not Found.");

        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(entity, cancellationToken);

        await _scoringService.RecalculateAndBroadcastAsync(
            entity.MatchId,
            broadcast: true,
            cancellationToken: cancellationToken);

        return request.Id;
    }
}
