using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Application.Cricket.TournamentRules;

public class TournamentRulesDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public string Format { get; set; } = string.Empty;
    public int OversPerInnings { get; set; }
    public int MaxOversPerBowler { get; set; }
    public int PowerplayOvers { get; set; }
    public int BallsPerOver { get; set; }
    public int MinPlayersPerTeam { get; set; }
    public int MaxPlayersPerTeam { get; set; }
    public int MaxPlayingXI { get; set; }
    public int? MaxForeignPlayers { get; set; }
    public bool AllowSuperOver { get; set; }
    public bool AllowDls { get; set; }
    public int WideBallRuns { get; set; }
    public int NoBallRuns { get; set; }
    public bool FreeHitOnNoBall { get; set; }
    public string? WinByTieBreakerRule { get; set; }
    public string? QualificationRule { get; set; }
    public string? CustomRulesJson { get; set; }
    public string? RulesDescription { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentRulesRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public string Format { get; set; } = "T20";
    public int OversPerInnings { get; set; } = 20;
    public int MaxOversPerBowler { get; set; } = 4;
    public int PowerplayOvers { get; set; } = 6;
    public int BallsPerOver { get; set; } = 6;
    public int MinPlayersPerTeam { get; set; } = 11;
    public int MaxPlayersPerTeam { get; set; } = 15;
    public int MaxPlayingXI { get; set; } = 11;
    public int? MaxForeignPlayers { get; set; }
    public bool AllowSuperOver { get; set; } = true;
    public bool AllowDls { get; set; }
    public int WideBallRuns { get; set; } = 1;
    public int NoBallRuns { get; set; } = 1;
    public bool FreeHitOnNoBall { get; set; } = true;
    public string? WinByTieBreakerRule { get; set; }
    public string? QualificationRule { get; set; }
    public string? CustomRulesJson { get; set; }
    public string? RulesDescription { get; set; }
}

public class CreateTournamentRulesRequestValidator : CustomValidator<CreateTournamentRulesRequest>
{
    public CreateTournamentRulesRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.OversPerInnings).GreaterThan(0);
    }
}

public class CreateTournamentRulesRequestHandler : IRequestHandler<CreateTournamentRulesRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRulesEntity> _repository;
    public CreateTournamentRulesRequestHandler(IRepositoryWithEvents<TournamentRulesEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTournamentRulesRequest request, CancellationToken cancellationToken)
    {
        var entity = new TournamentRulesEntity(
            request.TournamentId,
            request.Format,
            request.OversPerInnings,
            request.MaxOversPerBowler,
            request.PowerplayOvers,
            request.BallsPerOver,
            request.MinPlayersPerTeam,
            request.MaxPlayersPerTeam,
            request.MaxPlayingXI,
            request.MaxForeignPlayers,
            request.AllowSuperOver,
            request.AllowDls,
            request.WideBallRuns,
            request.NoBallRuns,
            request.FreeHitOnNoBall,
            request.WinByTieBreakerRule,
            request.QualificationRule,
            request.CustomRulesJson,
            request.RulesDescription);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateTournamentRulesRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Format { get; set; } = "T20";
    public int OversPerInnings { get; set; } = 20;
    public int MaxOversPerBowler { get; set; } = 4;
    public int PowerplayOvers { get; set; } = 6;
    public int BallsPerOver { get; set; } = 6;
    public int MinPlayersPerTeam { get; set; } = 11;
    public int MaxPlayersPerTeam { get; set; } = 15;
    public int MaxPlayingXI { get; set; } = 11;
    public int? MaxForeignPlayers { get; set; }
    public bool AllowSuperOver { get; set; } = true;
    public bool AllowDls { get; set; }
    public int WideBallRuns { get; set; } = 1;
    public int NoBallRuns { get; set; } = 1;
    public bool FreeHitOnNoBall { get; set; } = true;
    public string? WinByTieBreakerRule { get; set; }
    public string? QualificationRule { get; set; }
    public string? CustomRulesJson { get; set; }
    public string? RulesDescription { get; set; }
}

public class UpdateTournamentRulesRequestHandler : IRequestHandler<UpdateTournamentRulesRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRulesEntity> _repository;
    public UpdateTournamentRulesRequestHandler(IRepositoryWithEvents<TournamentRulesEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateTournamentRulesRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRules {request.Id} not found.");

        entity.Update(
            request.Format,
            request.OversPerInnings,
            request.MaxOversPerBowler,
            request.PowerplayOvers,
            request.BallsPerOver,
            request.MinPlayersPerTeam,
            request.MaxPlayersPerTeam,
            request.MaxPlayingXI,
            request.MaxForeignPlayers,
            request.AllowSuperOver,
            request.AllowDls,
            request.WideBallRuns,
            request.NoBallRuns,
            request.FreeHitOnNoBall,
            request.WinByTieBreakerRule,
            request.QualificationRule,
            request.CustomRulesJson,
            request.RulesDescription);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentRulesRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTournamentRulesRequest(Guid id) => Id = id;
}

public class DeleteTournamentRulesRequestHandler : IRequestHandler<DeleteTournamentRulesRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRulesEntity> _repository;
    public DeleteTournamentRulesRequestHandler(IRepositoryWithEvents<TournamentRulesEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteTournamentRulesRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRules {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentRulesRequest : IRequest<TournamentRulesDto>
{
    public Guid Id { get; set; }
    public GetTournamentRulesRequest(Guid id) => Id = id;
}

public class GetTournamentRulesByTournamentRequest : IRequest<TournamentRulesDto>
{
    public Guid TournamentId { get; set; }
    public GetTournamentRulesByTournamentRequest(Guid tournamentId) => TournamentId = tournamentId;
}

public class TournamentRulesByIdSpec : Specification<TournamentRulesEntity, TournamentRulesDto>, ISingleResultSpecification
{
    public TournamentRulesByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class TournamentRulesByTournamentSpec : Specification<TournamentRulesEntity, TournamentRulesDto>, ISingleResultSpecification
{
    public TournamentRulesByTournamentSpec(Guid tournamentId) => Query.Where(x => x.TournamentId == tournamentId && !x.Deleted);
}

public class GetTournamentRulesRequestHandler : IRequestHandler<GetTournamentRulesRequest, TournamentRulesDto>
{
    private readonly IReadRepository<TournamentRulesEntity> _repository;
    public GetTournamentRulesRequestHandler(IReadRepository<TournamentRulesEntity> repository) => _repository = repository;

    public async Task<TournamentRulesDto> Handle(GetTournamentRulesRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TournamentRulesByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TournamentRules {request.Id} not found.");
}

public class GetTournamentRulesByTournamentRequestHandler : IRequestHandler<GetTournamentRulesByTournamentRequest, TournamentRulesDto>
{
    private readonly IReadRepository<TournamentRulesEntity> _repository;
    public GetTournamentRulesByTournamentRequestHandler(IReadRepository<TournamentRulesEntity> repository) => _repository = repository;

    public async Task<TournamentRulesDto> Handle(GetTournamentRulesByTournamentRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TournamentRulesByTournamentSpec(request.TournamentId), cancellationToken)
        ?? throw new NotFoundException($"TournamentRules for Tournament {request.TournamentId} not found.");
}

public class SearchTournamentRulesRequest : PaginationFilter, IRequest<PaginationResponse<TournamentRulesDto>>
{
    public Guid? TournamentId { get; set; }
    public string? Format { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchTournamentRulesSpec : EntitiesByPaginationFilterSpec<TournamentRulesEntity, TournamentRulesDto>
{
    public SearchTournamentRulesSpec(SearchTournamentRulesRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.Format == request.Format, !string.IsNullOrWhiteSpace(request.Format))
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue);
    }
}

public class SearchTournamentRulesRequestHandler : IRequestHandler<SearchTournamentRulesRequest, PaginationResponse<TournamentRulesDto>>
{
    private readonly IReadRepository<TournamentRulesEntity> _repository;
    public SearchTournamentRulesRequestHandler(IReadRepository<TournamentRulesEntity> repository) => _repository = repository;

    public Task<PaginationResponse<TournamentRulesDto>> Handle(SearchTournamentRulesRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentRulesSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
