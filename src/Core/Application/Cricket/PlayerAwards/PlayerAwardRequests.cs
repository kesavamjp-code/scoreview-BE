using PlayerAwardEntity = FSH.WebApi.Domain.Cricket.PlayerAwards.PlayerAward;

namespace FSH.WebApi.Application.Cricket.PlayerAwards;

public class PlayerAwardDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid? MatchId { get; set; }
    public Guid PlayerId { get; set; }
    public Guid? TeamId { get; set; }
    public string AwardType { get; set; } = string.Empty;
    public string AwardTitle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime AwardDate { get; set; }
    public bool IsActive { get; set; }
}

public class CreatePlayerAwardRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid? MatchId { get; set; }
    public Guid PlayerId { get; set; }
    public Guid? TeamId { get; set; }
    public string AwardType { get; set; } = "PlayerOfTheMatch";
    public string AwardTitle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? AwardDate { get; set; }
}

public class CreatePlayerAwardRequestValidator : CustomValidator<CreatePlayerAwardRequest>
{
    public CreatePlayerAwardRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.PlayerId).NotEmpty();
        RuleFor(x => x.AwardType).NotEmpty();
    }
}

public class CreatePlayerAwardRequestHandler : IRequestHandler<CreatePlayerAwardRequest, Guid>
{
    private readonly IRepositoryWithEvents<PlayerAwardEntity> _repository;
    public CreatePlayerAwardRequestHandler(IRepositoryWithEvents<PlayerAwardEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(CreatePlayerAwardRequest request, CancellationToken cancellationToken)
    {
        var entity = new PlayerAwardEntity(
            request.TournamentId,
            request.MatchId,
            request.PlayerId,
            request.TeamId,
            request.AwardType,
            request.AwardTitle,
            request.Description,
            request.AwardDate);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdatePlayerAwardRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public Guid? TeamId { get; set; }
    public string AwardType { get; set; } = "PlayerOfTheMatch";
    public string AwardTitle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? AwardDate { get; set; }
}

public class UpdatePlayerAwardRequestHandler : IRequestHandler<UpdatePlayerAwardRequest, Guid>
{
    private readonly IRepositoryWithEvents<PlayerAwardEntity> _repository;
    public UpdatePlayerAwardRequestHandler(IRepositoryWithEvents<PlayerAwardEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdatePlayerAwardRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"PlayerAward {request.Id} not found.");
        entity.Update(request.PlayerId, request.TeamId, request.AwardType, request.AwardTitle, request.Description, request.AwardDate);
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeletePlayerAwardRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeletePlayerAwardRequest(Guid id) => Id = id;
}

public class DeletePlayerAwardRequestHandler : IRequestHandler<DeletePlayerAwardRequest, Guid>
{
    private readonly IRepositoryWithEvents<PlayerAwardEntity> _repository;
    public DeletePlayerAwardRequestHandler(IRepositoryWithEvents<PlayerAwardEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(DeletePlayerAwardRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"PlayerAward {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetPlayerAwardRequest : IRequest<PlayerAwardDto>
{
    public Guid Id { get; set; }
    public GetPlayerAwardRequest(Guid id) => Id = id;
}

public class PlayerAwardByIdSpec : Specification<PlayerAwardEntity, PlayerAwardDto>, ISingleResultSpecification
{
    public PlayerAwardByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetPlayerAwardRequestHandler : IRequestHandler<GetPlayerAwardRequest, PlayerAwardDto>
{
    private readonly IReadRepository<PlayerAwardEntity> _repository;
    public GetPlayerAwardRequestHandler(IReadRepository<PlayerAwardEntity> repository) => _repository = repository;

    public async Task<PlayerAwardDto> Handle(GetPlayerAwardRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new PlayerAwardByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"PlayerAward {request.Id} not found.");
}

public class SearchPlayerAwardsRequest : PaginationFilter, IRequest<PaginationResponse<PlayerAwardDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? MatchId { get; set; }
    public Guid? PlayerId { get; set; }
    public string? AwardType { get; set; }
}

public class SearchPlayerAwardsSpec : EntitiesByPaginationFilterSpec<PlayerAwardEntity, PlayerAwardDto>
{
    public SearchPlayerAwardsSpec(SearchPlayerAwardsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.PlayerId == request.PlayerId, request.PlayerId.HasValue)
            .Where(x => x.AwardType == request.AwardType, !string.IsNullOrWhiteSpace(request.AwardType))
            .OrderByDescending(x => x.AwardDate);
    }
}

public class SearchPlayerAwardsRequestHandler : IRequestHandler<SearchPlayerAwardsRequest, PaginationResponse<PlayerAwardDto>>
{
    private readonly IReadRepository<PlayerAwardEntity> _repository;
    public SearchPlayerAwardsRequestHandler(IReadRepository<PlayerAwardEntity> repository) => _repository = repository;

    public Task<PaginationResponse<PlayerAwardDto>> Handle(SearchPlayerAwardsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchPlayerAwardsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
