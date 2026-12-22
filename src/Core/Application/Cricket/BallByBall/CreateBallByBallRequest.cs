
using FSH.WebApi.Application.Cricket.LiveScoring;
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;

namespace FSH.WebApi.Application.Cricket.BallByBall;

public class CreateBallByBallRequest : IRequest<Guid>
{
    public Guid MatchId { get; set; }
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

public class CreateBallByBallRequestValidator : CustomValidator<CreateBallByBallRequest>
{
    public CreateBallByBallRequestValidator()
    {
        RuleFor(x => x.MatchId).NotEmpty();
    }
}

public class CreateBallByBallRequestHandler : IRequestHandler<CreateBallByBallRequest, Guid>
{
    private readonly IRepositoryWithEvents<BallByBallEntity> _repository;
    private readonly IMatchScoringService _scoringService;

    public CreateBallByBallRequestHandler(
        IRepositoryWithEvents<BallByBallEntity> repository,
        IMatchScoringService scoringService)
    {
        _repository = repository;
        _scoringService = scoringService;
    }

    public async Task<Guid> Handle(
        CreateBallByBallRequest request,
        CancellationToken cancellationToken)
    {
        var entity = new BallByBallEntity(
            request.MatchId,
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

        await _repository.AddAsync(entity, cancellationToken);

        await _scoringService.RecalculateAndBroadcastAsync(
            request.MatchId,
            request.BatsmanId,
            null,
            request.BowlerId,
            broadcast: true,
            cancellationToken: cancellationToken);

        return entity.Id;
    }
}
