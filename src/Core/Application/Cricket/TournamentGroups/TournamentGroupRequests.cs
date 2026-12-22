using FSH.WebApi.Domain.Cricket.TournamentGroups;

namespace FSH.WebApi.Application.Cricket.TournamentGroups;

public class TournamentGroupDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string? GroupCode { get; set; }
    public int MaxTeams { get; set; }
    public int QualificationCount { get; set; }
    public int DisplayOrder { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentGroupRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string? GroupCode { get; set; }
    public int MaxTeams { get; set; }
    public int QualificationCount { get; set; } = 2;
    public int DisplayOrder { get; set; } = 1;
    public string? Description { get; set; }
}

public class CreateTournamentGroupRequestValidator : CustomValidator<CreateTournamentGroupRequest>
{
    public CreateTournamentGroupRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.GroupName).NotEmpty().MaximumLength(150);
    }
}

public class CreateTournamentGroupRequestHandler : IRequestHandler<CreateTournamentGroupRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentGroup> _repository;
    public CreateTournamentGroupRequestHandler(IRepositoryWithEvents<TournamentGroup> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTournamentGroupRequest request, CancellationToken cancellationToken)
    {
        var entity = new TournamentGroup(
            request.TournamentId,
            request.TournamentRoundId,
            request.GroupName,
            request.GroupCode,
            request.MaxTeams,
            request.QualificationCount,
            request.DisplayOrder,
            request.Description);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateTournamentGroupRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string? GroupCode { get; set; }
    public int MaxTeams { get; set; }
    public int QualificationCount { get; set; } = 2;
    public int DisplayOrder { get; set; } = 1;
    public string? Description { get; set; }
}

public class UpdateTournamentGroupRequestHandler : IRequestHandler<UpdateTournamentGroupRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentGroup> _repository;
    public UpdateTournamentGroupRequestHandler(IRepositoryWithEvents<TournamentGroup> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateTournamentGroupRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentGroup {request.Id} not found.");

        entity.Update(
            request.TournamentRoundId,
            request.GroupName,
            request.GroupCode,
            request.MaxTeams,
            request.QualificationCount,
            request.DisplayOrder,
            request.Description);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentGroupRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTournamentGroupRequest(Guid id) => Id = id;
}

public class DeleteTournamentGroupRequestHandler : IRequestHandler<DeleteTournamentGroupRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentGroup> _repository;
    public DeleteTournamentGroupRequestHandler(IRepositoryWithEvents<TournamentGroup> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteTournamentGroupRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentGroup {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentGroupRequest : IRequest<TournamentGroupDto>
{
    public Guid Id { get; set; }
    public GetTournamentGroupRequest(Guid id) => Id = id;
}

public class TournamentGroupByIdSpec : Specification<TournamentGroup, TournamentGroupDto>, ISingleResultSpecification
{
    public TournamentGroupByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetTournamentGroupRequestHandler : IRequestHandler<GetTournamentGroupRequest, TournamentGroupDto>
{
    private readonly IReadRepository<TournamentGroup> _repository;
    public GetTournamentGroupRequestHandler(IReadRepository<TournamentGroup> repository) => _repository = repository;

    public async Task<TournamentGroupDto> Handle(GetTournamentGroupRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TournamentGroupByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TournamentGroup {request.Id} not found.");
}

public class SearchTournamentGroupsRequest : PaginationFilter, IRequest<PaginationResponse<TournamentGroupDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchTournamentGroupsSpec : EntitiesByPaginationFilterSpec<TournamentGroup, TournamentGroupDto>
{
    public SearchTournamentGroupsSpec(SearchTournamentGroupsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TournamentRoundId == request.TournamentRoundId, request.TournamentRoundId.HasValue)
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.DisplayOrder);
    }
}

public class SearchTournamentGroupsRequestHandler : IRequestHandler<SearchTournamentGroupsRequest, PaginationResponse<TournamentGroupDto>>
{
    private readonly IReadRepository<TournamentGroup> _repository;
    public SearchTournamentGroupsRequestHandler(IReadRepository<TournamentGroup> repository) => _repository = repository;

    public Task<PaginationResponse<TournamentGroupDto>> Handle(SearchTournamentGroupsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentGroupsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}

