
using FSH.WebApi.Application.Cricket.LiveScoring;
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;

namespace FSH.WebApi.Application.Cricket.BallByBall;

public class UpdateBallByBallRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public int InningsNumber { get; set; }

    public int OverNumber { get; set; }

    public int BallNumber { get; set; }

    public Guid? BatsmanId { get; set; }

    public Guid? BowlerId { get; set; }

    public int RunsScored { get; set; }

    public int ExtraRuns { get; set; }

    public string? ExtraType { get; set; }

    public bool IsWicket { get; set; }

    public string? WicketType { get; set; }

    public Guid? DismissedPlayerId { get; set; }
}

public class UpdateBallByBallRequestValidator : CustomValidator<UpdateBallByBallRequest>
{
    public UpdateBallByBallRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class UpdateBallByBallRequestHandler : IRequestHandler<UpdateBallByBallRequest, Guid>
{
    private readonly IRepositoryWithEvents<BallByBallEntity> _repository;
    private readonly IMatchScoringService _scoringService;

    public UpdateBallByBallRequestHandler(
        IRepositoryWithEvents<BallByBallEntity> repository,
        IMatchScoringService scoringService)
    {
        _repository = repository;
        _scoringService = scoringService;
    }

    public async Task<Guid> Handle(
        UpdateBallByBallRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException($"BallByBall {request.Id} Not Found.");

        entity.Update(
            request.InningsNumber,
            request.OverNumber,
            request.BallNumber,
            request.BatsmanId,
            request.BowlerId,
            request.RunsScored,
            request.ExtraRuns,
            request.ExtraType,
            request.IsWicket,
            request.WicketType,
            request.DismissedPlayerId);

        await _repository.UpdateAsync(entity, cancellationToken);

        await _scoringService.RecalculateAndBroadcastAsync(
            entity.MatchId,
            request.BatsmanId,
            null,
            request.BowlerId,
            broadcast: true,
            cancellationToken: cancellationToken);

        return request.Id;
    }
}
