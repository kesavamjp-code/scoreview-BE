using FSH.WebApi.Application.Cricket.TournamentPointsTable;
using FSH.WebApi.Domain.Cricket.Matches;
using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;

namespace FSH.WebApi.Application.Cricket.MatchResult;

public class DeleteMatchResultRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteMatchResultRequest(Guid id)
    {
        Id = id;
    }
}

public class DeleteMatchResultRequestHandler : IRequestHandler<DeleteMatchResultRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchResultEntity> _repository;
    private readonly IReadRepository<Match> _matchRepository;
    private readonly IPointsTableService _pointsTableService;

    public DeleteMatchResultRequestHandler(
        IRepositoryWithEvents<MatchResultEntity> repository,
        IReadRepository<Match> matchRepository,
        IPointsTableService pointsTableService)
    {
        _repository = repository;
        _matchRepository = matchRepository;
        _pointsTableService = pointsTableService;
    }

    public async Task<Guid> Handle(DeleteMatchResultRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException("Match Result not found.");

        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(entity, cancellationToken);

        var match = await _matchRepository.GetByIdAsync(entity.MatchId, cancellationToken);
        if (match is not null)
        {
            await _pointsTableService.RecalculateAsync(match.TournamentId, cancellationToken);
        }

        return request.Id;
    }
}