using FSH.WebApi.Domain.Cricket.TournamentRounds;

namespace FSH.WebApi.Application.Cricket.TournamentRounds;

public class TournamentRoundDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RoundType { get; set; } = string.Empty;
    public int RoundOrder { get; set; }
    public int? OversPerMatch { get; set; }
    public int? NumberOfTeams { get; set; }
    public int? QualificationCount { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsKnockout { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentRoundRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RoundType { get; set; } = "League";
    public int RoundOrder { get; set; } = 1;
    public int? OversPerMatch { get; set; }
    public int? NumberOfTeams { get; set; }
    public int? QualificationCount { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Upcoming";
    public bool IsKnockout { get; set; }
}

public class CreateTournamentRoundRequestValidator : CustomValidator<CreateTournamentRoundRequest>
{
    public CreateTournamentRoundRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}

public class CreateTournamentRoundRequestHandler : IRequestHandler<CreateTournamentRoundRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRound> _repository;
    public CreateTournamentRoundRequestHandler(IRepositoryWithEvents<TournamentRound> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTournamentRoundRequest request, CancellationToken cancellationToken)
    {
        var entity = new TournamentRound(
            request.TournamentId,
            request.Name,
            request.RoundType,
            request.RoundOrder,
            request.OversPerMatch,
            request.NumberOfTeams,
            request.QualificationCount,
            request.StartDate,
            request.EndDate,
            request.Status,
            request.IsKnockout);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateTournamentRoundRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RoundType { get; set; } = "League";
    public int RoundOrder { get; set; } = 1;
    public int? OversPerMatch { get; set; }
    public int? NumberOfTeams { get; set; }
    public int? QualificationCount { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Upcoming";
    public bool IsKnockout { get; set; }
}

public class UpdateTournamentRoundRequestHandler : IRequestHandler<UpdateTournamentRoundRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRound> _repository;
    public UpdateTournamentRoundRequestHandler(IRepositoryWithEvents<TournamentRound> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateTournamentRoundRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRound {request.Id} not found.");

        entity.Update(
            request.Name,
            request.RoundType,
            request.RoundOrder,
            request.OversPerMatch,
            request.NumberOfTeams,
            request.QualificationCount,
            request.StartDate,
            request.EndDate,
            request.Status,
            request.IsKnockout);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentRoundRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTournamentRoundRequest(Guid id) => Id = id;
}

public class DeleteTournamentRoundRequestHandler : IRequestHandler<DeleteTournamentRoundRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRound> _repository;
    public DeleteTournamentRoundRequestHandler(IRepositoryWithEvents<TournamentRound> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteTournamentRoundRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRound {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentRoundRequest : IRequest<TournamentRoundDto>
{
    public Guid Id { get; set; }
    public GetTournamentRoundRequest(Guid id) => Id = id;
}

public class TournamentRoundByIdSpec : Specification<TournamentRound, TournamentRoundDto>, ISingleResultSpecification
{
    public TournamentRoundByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetTournamentRoundRequestHandler : IRequestHandler<GetTournamentRoundRequest, TournamentRoundDto>
{
    private readonly IReadRepository<TournamentRound> _repository;
    public GetTournamentRoundRequestHandler(IReadRepository<TournamentRound> repository) => _repository = repository;

    public async Task<TournamentRoundDto> Handle(GetTournamentRoundRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TournamentRoundByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TournamentRound {request.Id} not found.");
}

public class SearchTournamentRoundsRequest : PaginationFilter, IRequest<PaginationResponse<TournamentRoundDto>>
{
    public Guid? TournamentId { get; set; }
    public string? RoundType { get; set; }
    public string? Status { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchTournamentRoundsSpec : EntitiesByPaginationFilterSpec<TournamentRound, TournamentRoundDto>
{
    public SearchTournamentRoundsSpec(SearchTournamentRoundsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.RoundType == request.RoundType, !string.IsNullOrWhiteSpace(request.RoundType))
            .Where(x => x.Status == request.Status, !string.IsNullOrWhiteSpace(request.Status))
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.RoundOrder);
    }
}

public class SearchTournamentRoundsRequestHandler : IRequestHandler<SearchTournamentRoundsRequest, PaginationResponse<TournamentRoundDto>>
{
    private readonly IReadRepository<TournamentRound> _repository;
    public SearchTournamentRoundsRequestHandler(IReadRepository<TournamentRound> repository) => _repository = repository;

    public Task<PaginationResponse<TournamentRoundDto>> Handle(SearchTournamentRoundsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentRoundsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
