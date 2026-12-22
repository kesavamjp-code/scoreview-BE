using TournamentPointsConfigEntity = FSH.WebApi.Domain.Cricket.TournamentPointsConfig.TournamentPointsConfig;

namespace FSH.WebApi.Application.Cricket.TournamentPointsConfig;

public class TournamentPointsConfigDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public decimal PointsForWin { get; set; }
    public decimal PointsForLoss { get; set; }
    public decimal PointsForTie { get; set; }
    public decimal PointsForNoResult { get; set; }
    public decimal PointsForAbandoned { get; set; }
    public bool BonusPointEnabled { get; set; }
    public decimal BonusPoints { get; set; }
    public bool UseNetRunRate { get; set; }
    public string TieBreakerOrder { get; set; } = string.Empty;
    public int TeamsQualifyingPerGroup { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentPointsConfigRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public decimal PointsForWin { get; set; } = 2m;
    public decimal PointsForLoss { get; set; }
    public decimal PointsForTie { get; set; } = 1m;
    public decimal PointsForNoResult { get; set; } = 1m;
    public decimal PointsForAbandoned { get; set; } = 1m;
    public bool BonusPointEnabled { get; set; }
    public decimal BonusPoints { get; set; }
    public bool UseNetRunRate { get; set; } = true;
    public string TieBreakerOrder { get; set; } = "Points,NetRunRate,Wins";
    public int TeamsQualifyingPerGroup { get; set; } = 2;
}

public class CreateTournamentPointsConfigRequestValidator : CustomValidator<CreateTournamentPointsConfigRequest>
{
    public CreateTournamentPointsConfigRequestValidator() => RuleFor(x => x.TournamentId).NotEmpty();
}

public class CreateTournamentPointsConfigRequestHandler : IRequestHandler<CreateTournamentPointsConfigRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentPointsConfigEntity> _repository;
    public CreateTournamentPointsConfigRequestHandler(IRepositoryWithEvents<TournamentPointsConfigEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTournamentPointsConfigRequest request, CancellationToken cancellationToken)
    {
        var entity = new TournamentPointsConfigEntity(
            request.TournamentId,
            request.PointsForWin,
            request.PointsForLoss,
            request.PointsForTie,
            request.PointsForNoResult,
            request.PointsForAbandoned,
            request.BonusPointEnabled,
            request.BonusPoints,
            request.UseNetRunRate,
            request.TieBreakerOrder,
            request.TeamsQualifyingPerGroup);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateTournamentPointsConfigRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public decimal PointsForWin { get; set; } = 2m;
    public decimal PointsForLoss { get; set; }
    public decimal PointsForTie { get; set; } = 1m;
    public decimal PointsForNoResult { get; set; } = 1m;
    public decimal PointsForAbandoned { get; set; } = 1m;
    public bool BonusPointEnabled { get; set; }
    public decimal BonusPoints { get; set; }
    public bool UseNetRunRate { get; set; } = true;
    public string TieBreakerOrder { get; set; } = "Points,NetRunRate,Wins";
    public int TeamsQualifyingPerGroup { get; set; } = 2;
}

public class UpdateTournamentPointsConfigRequestHandler : IRequestHandler<UpdateTournamentPointsConfigRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentPointsConfigEntity> _repository;
    public UpdateTournamentPointsConfigRequestHandler(IRepositoryWithEvents<TournamentPointsConfigEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateTournamentPointsConfigRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentPointsConfig {request.Id} not found.");

        entity.Update(
            request.PointsForWin,
            request.PointsForLoss,
            request.PointsForTie,
            request.PointsForNoResult,
            request.PointsForAbandoned,
            request.BonusPointEnabled,
            request.BonusPoints,
            request.UseNetRunRate,
            request.TieBreakerOrder,
            request.TeamsQualifyingPerGroup);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentPointsConfigRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTournamentPointsConfigRequest(Guid id) => Id = id;
}

public class DeleteTournamentPointsConfigRequestHandler : IRequestHandler<DeleteTournamentPointsConfigRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentPointsConfigEntity> _repository;
    public DeleteTournamentPointsConfigRequestHandler(IRepositoryWithEvents<TournamentPointsConfigEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteTournamentPointsConfigRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentPointsConfig {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentPointsConfigRequest : IRequest<TournamentPointsConfigDto>
{
    public Guid Id { get; set; }
    public GetTournamentPointsConfigRequest(Guid id) => Id = id;
}

public class GetTournamentPointsConfigByTournamentRequest : IRequest<TournamentPointsConfigDto>
{
    public Guid TournamentId { get; set; }
    public GetTournamentPointsConfigByTournamentRequest(Guid tournamentId) => TournamentId = tournamentId;
}

public class PointsConfigByIdSpec : Specification<TournamentPointsConfigEntity, TournamentPointsConfigDto>, ISingleResultSpecification
{
    public PointsConfigByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class PointsConfigByTournamentSpec : Specification<TournamentPointsConfigEntity, TournamentPointsConfigDto>, ISingleResultSpecification
{
    public PointsConfigByTournamentSpec(Guid tournamentId) => Query.Where(x => x.TournamentId == tournamentId && !x.Deleted);
}

public class GetTournamentPointsConfigRequestHandler : IRequestHandler<GetTournamentPointsConfigRequest, TournamentPointsConfigDto>
{
    private readonly IReadRepository<TournamentPointsConfigEntity> _repository;
    public GetTournamentPointsConfigRequestHandler(IReadRepository<TournamentPointsConfigEntity> repository) => _repository = repository;

    public async Task<TournamentPointsConfigDto> Handle(GetTournamentPointsConfigRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new PointsConfigByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TournamentPointsConfig {request.Id} not found.");
}

public class GetTournamentPointsConfigByTournamentRequestHandler : IRequestHandler<GetTournamentPointsConfigByTournamentRequest, TournamentPointsConfigDto>
{
    private readonly IReadRepository<TournamentPointsConfigEntity> _repository;
    public GetTournamentPointsConfigByTournamentRequestHandler(IReadRepository<TournamentPointsConfigEntity> repository) => _repository = repository;

    public async Task<TournamentPointsConfigDto> Handle(GetTournamentPointsConfigByTournamentRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new PointsConfigByTournamentSpec(request.TournamentId), cancellationToken)
        ?? throw new NotFoundException($"TournamentPointsConfig for Tournament {request.TournamentId} not found.");
}

public class SearchTournamentPointsConfigRequest : PaginationFilter, IRequest<PaginationResponse<TournamentPointsConfigDto>>
{
    public Guid? TournamentId { get; set; }
}

public class SearchTournamentPointsConfigSpec : EntitiesByPaginationFilterSpec<TournamentPointsConfigEntity, TournamentPointsConfigDto>
{
    public SearchTournamentPointsConfigSpec(SearchTournamentPointsConfigRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue);
    }
}

public class SearchTournamentPointsConfigRequestHandler : IRequestHandler<SearchTournamentPointsConfigRequest, PaginationResponse<TournamentPointsConfigDto>>
{
    private readonly IReadRepository<TournamentPointsConfigEntity> _repository;
    public SearchTournamentPointsConfigRequestHandler(IReadRepository<TournamentPointsConfigEntity> repository) => _repository = repository;

    public Task<PaginationResponse<TournamentPointsConfigDto>> Handle(SearchTournamentPointsConfigRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentPointsConfigSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
