using FSH.WebApi.Application.Cricket.TournamentPointsTable;
using FSH.WebApi.Domain.Cricket.Matches;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;

namespace FSH.WebApi.Application.Cricket.MatchResult;

public class UpdateMatchResultRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid? WinnerTeamId { get; set; }
    public string ResultType { get; set; } = string.Empty;
    public int? WinByRuns { get; set; }
    public int? WinByWickets { get; set; }
    public string? ResultDescription { get; set; }
}

public class UpdateMatchResultRequestValidator : CustomValidator<UpdateMatchResultRequest>
{
    public UpdateMatchResultRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ResultType).NotEmpty();
    }
}

public class UpdateMatchResultRequestHandler : IRequestHandler<UpdateMatchResultRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchResultEntity> _repository;
    private readonly IReadRepository<Match> _matchRepository;
    private readonly IPointsTableService _pointsTableService;

    public UpdateMatchResultRequestHandler(
        IRepositoryWithEvents<MatchResultEntity> repository,
        IReadRepository<Match> matchRepository,
        IPointsTableService pointsTableService)
    {
        _repository = repository;
        _matchRepository = matchRepository;
        _pointsTableService = pointsTableService;
    }

    public async Task<Guid> Handle(UpdateMatchResultRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException("Match Result not found.");

        entity.Update(
            request.WinnerTeamId,
            request.ResultType,
            request.WinByRuns,
            request.WinByWickets,
            request.ResultDescription);

        await _repository.UpdateAsync(entity, cancellationToken);

        var match = await _matchRepository.GetByIdAsync(entity.MatchId, cancellationToken);
        if (match is not null)
        {
            await _pointsTableService.RecalculateAsync(match.TournamentId, cancellationToken);
        }

        return entity.Id;
    }
}