
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;

namespace FSH.WebApi.Application.Cricket.MatchInnings;

public class CreateMatchInningsRequest : IRequest<Guid>
{
    public Guid MatchId { get; set; }

    public int InningsNumber { get; set; }

    public Guid BattingTeamId { get; set; }

    public Guid BowlingTeamId { get; set; }

    public int TotalRuns { get; set; }

    public int TotalWickets { get; set; }

    public decimal TotalOvers { get; set; }

    public bool IsCompleted { get; set; }
}

public class CreateMatchInningsRequestValidator : CustomValidator<CreateMatchInningsRequest>
{
    public CreateMatchInningsRequestValidator()
    {
        RuleFor(x => x.MatchId).NotEmpty();
    }
}

public class CreateMatchInningsRequestHandler : IRequestHandler<CreateMatchInningsRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchInningsEntity> _repository;

    public CreateMatchInningsRequestHandler(IRepositoryWithEvents<MatchInningsEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateMatchInningsRequest request,
        CancellationToken cancellationToken)
    {
        var entity = new MatchInningsEntity(
            request.MatchId,
            request.InningsNumber,
            request.BattingTeamId,
            request.BowlingTeamId,
            request.TotalRuns,
            request.TotalWickets,
            request.TotalOvers,
            request.IsCompleted);

        await _repository.AddAsync(entity, cancellationToken);

        return entity.Id;
    }
}
