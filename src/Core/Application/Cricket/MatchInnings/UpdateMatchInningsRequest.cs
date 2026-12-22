
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;

namespace FSH.WebApi.Application.Cricket.MatchInnings;

public class UpdateMatchInningsRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public int InningsNumber { get; set; }

    public Guid BattingTeamId { get; set; }

    public Guid BowlingTeamId { get; set; }

    public int TotalRuns { get; set; }

    public int TotalWickets { get; set; }

    public decimal TotalOvers { get; set; }

    public bool IsCompleted { get; set; }
}

public class UpdateMatchInningsRequestValidator : CustomValidator<UpdateMatchInningsRequest>
{
    public UpdateMatchInningsRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class UpdateMatchInningsRequestHandler : IRequestHandler<UpdateMatchInningsRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchInningsEntity> _repository;

    public UpdateMatchInningsRequestHandler(IRepositoryWithEvents<MatchInningsEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        UpdateMatchInningsRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException($"MatchInnings {request.Id} Not Found.");

        entity.Update(
            request.InningsNumber,
            request.BattingTeamId,
            request.BowlingTeamId,
            request.TotalRuns,
            request.TotalWickets,
            request.TotalOvers,
            request.IsCompleted);

        await _repository.UpdateAsync(entity, cancellationToken);

        return request.Id;
    }
}
