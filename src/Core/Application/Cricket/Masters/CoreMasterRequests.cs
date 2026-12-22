using FSH.WebApi.Domain.Cricket.Masters;
using MatchType = FSH.WebApi.Domain.Cricket.Masters.MatchType;
using MatchTypeMaster = FSH.WebApi.Domain.Cricket.Masters.MatchType;

namespace FSH.WebApi.Application.Cricket.Masters;

// ==================== TOURNAMENT CATEGORY ====================
public class TournamentCategoryDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentCategoryRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreateTournamentCategoryRequestValidator : CustomValidator<CreateTournamentCategoryRequest>
{
    public CreateTournamentCategoryRequestValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
}

public class CreateTournamentCategoryRequestHandler : IRequestHandler<CreateTournamentCategoryRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentCategory> _repo;
    public CreateTournamentCategoryRequestHandler(IRepositoryWithEvents<TournamentCategory> repo) => _repo = repo;
    public async Task<Guid> Handle(CreateTournamentCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = new TournamentCategory(request.Name, request.Code, request.Description, request.DisplayOrder);
        await _repo.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateTournamentCategoryRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateTournamentCategoryRequestHandler : IRequestHandler<UpdateTournamentCategoryRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentCategory> _repo;
    public UpdateTournamentCategoryRequestHandler(IRepositoryWithEvents<TournamentCategory> repo) => _repo = repo;
    public async Task<Guid> Handle(UpdateTournamentCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"TournamentCategory {request.Id} not found.");
        entity.Update(request.Name, request.Code, request.Description, request.DisplayOrder, request.IsActive);
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentCategoryRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTournamentCategoryRequest(Guid id) => Id = id;
}

public class DeleteTournamentCategoryRequestHandler : IRequestHandler<DeleteTournamentCategoryRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentCategory> _repo;
    public DeleteTournamentCategoryRequestHandler(IRepositoryWithEvents<TournamentCategory> repo) => _repo = repo;
    public async Task<Guid> Handle(DeleteTournamentCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"TournamentCategory {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentCategoryRequest : IRequest<TournamentCategoryDto>
{
    public Guid Id { get; set; }
    public GetTournamentCategoryRequest(Guid id) => Id = id;
}

public class TournamentCategoryByIdSpec : Specification<TournamentCategory, TournamentCategoryDto>, ISingleResultSpecification
{
    public TournamentCategoryByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetTournamentCategoryRequestHandler : IRequestHandler<GetTournamentCategoryRequest, TournamentCategoryDto>
{
    private readonly IReadRepository<TournamentCategory> _repo;
    public GetTournamentCategoryRequestHandler(IReadRepository<TournamentCategory> repo) => _repo = repo;
    public async Task<TournamentCategoryDto> Handle(GetTournamentCategoryRequest request, CancellationToken cancellationToken) =>
        await _repo.FirstOrDefaultAsync(new TournamentCategoryByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TournamentCategory {request.Id} not found.");
}

public class GetAllTournamentCategoriesRequest : IRequest<List<TournamentCategoryDto>>
{
}

public class ActiveTournamentCategoriesSpec : Specification<TournamentCategory, TournamentCategoryDto>
{
    public ActiveTournamentCategoriesSpec() => Query.Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name);
}

public class GetAllTournamentCategoriesRequestHandler : IRequestHandler<GetAllTournamentCategoriesRequest, List<TournamentCategoryDto>>
{
    private readonly IReadRepository<TournamentCategory> _repo;
    public GetAllTournamentCategoriesRequestHandler(IReadRepository<TournamentCategory> repo) => _repo = repo;
    public Task<List<TournamentCategoryDto>> Handle(GetAllTournamentCategoriesRequest request, CancellationToken cancellationToken) =>
        _repo.ListAsync(new ActiveTournamentCategoriesSpec(), cancellationToken);
}

public class SearchTournamentCategoriesRequest : PaginationFilter, IRequest<PaginationResponse<TournamentCategoryDto>>
{
    public bool? IsActive { get; set; }
}

public class SearchTournamentCategoriesSpec : EntitiesByPaginationFilterSpec<TournamentCategory, TournamentCategoryDto>
{
    public SearchTournamentCategoriesSpec(SearchTournamentCategoriesRequest request) : base(request) =>
        Query.Where(x => !x.Deleted).Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue).OrderBy(x => x.DisplayOrder);
}

public class SearchTournamentCategoriesRequestHandler : IRequestHandler<SearchTournamentCategoriesRequest, PaginationResponse<TournamentCategoryDto>>
{
    private readonly IReadRepository<TournamentCategory> _repo;
    public SearchTournamentCategoriesRequestHandler(IReadRepository<TournamentCategory> repo) => _repo = repo;
    public Task<PaginationResponse<TournamentCategoryDto>> Handle(SearchTournamentCategoriesRequest request, CancellationToken cancellationToken) =>
        _repo.PaginatedListAsync(new SearchTournamentCategoriesSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}

// ==================== BALL TYPE ====================
public class BallTypeDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Color { get; set; }
    public int? WeightGrams { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class CreateBallTypeRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Color { get; set; }
    public int? WeightGrams { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreateBallTypeRequestValidator : CustomValidator<CreateBallTypeRequest>
{
    public CreateBallTypeRequestValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
}

public class CreateBallTypeRequestHandler : IRequestHandler<CreateBallTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<BallType> _repo;
    public CreateBallTypeRequestHandler(IRepositoryWithEvents<BallType> repo) => _repo = repo;
    public async Task<Guid> Handle(CreateBallTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = new BallType(request.Name, request.Code, request.Color, request.WeightGrams, request.Description, request.DisplayOrder);
        await _repo.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateBallTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Color { get; set; }
    public int? WeightGrams { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateBallTypeRequestHandler : IRequestHandler<UpdateBallTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<BallType> _repo;
    public UpdateBallTypeRequestHandler(IRepositoryWithEvents<BallType> repo) => _repo = repo;
    public async Task<Guid> Handle(UpdateBallTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"BallType {request.Id} not found.");
        entity.Update(request.Name, request.Code, request.Color, request.WeightGrams, request.Description, request.DisplayOrder, request.IsActive);
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteBallTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteBallTypeRequest(Guid id) => Id = id;
}

public class DeleteBallTypeRequestHandler : IRequestHandler<DeleteBallTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<BallType> _repo;
    public DeleteBallTypeRequestHandler(IRepositoryWithEvents<BallType> repo) => _repo = repo;
    public async Task<Guid> Handle(DeleteBallTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"BallType {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetBallTypeRequest : IRequest<BallTypeDto>
{
    public Guid Id { get; set; }
    public GetBallTypeRequest(Guid id) => Id = id;
}

public class BallTypeByIdSpec : Specification<BallType, BallTypeDto>, ISingleResultSpecification
{
    public BallTypeByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetBallTypeRequestHandler : IRequestHandler<GetBallTypeRequest, BallTypeDto>
{
    private readonly IReadRepository<BallType> _repo;
    public GetBallTypeRequestHandler(IReadRepository<BallType> repo) => _repo = repo;
    public async Task<BallTypeDto> Handle(GetBallTypeRequest request, CancellationToken cancellationToken) =>
        await _repo.FirstOrDefaultAsync(new BallTypeByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"BallType {request.Id} not found.");
}

public class GetAllBallTypesRequest : IRequest<List<BallTypeDto>>
{
}

public class ActiveBallTypesSpec : Specification<BallType, BallTypeDto>
{
    public ActiveBallTypesSpec() => Query.Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name);
}

public class GetAllBallTypesRequestHandler : IRequestHandler<GetAllBallTypesRequest, List<BallTypeDto>>
{
    private readonly IReadRepository<BallType> _repo;
    public GetAllBallTypesRequestHandler(IReadRepository<BallType> repo) => _repo = repo;
    public Task<List<BallTypeDto>> Handle(GetAllBallTypesRequest request, CancellationToken cancellationToken) =>
        _repo.ListAsync(new ActiveBallTypesSpec(), cancellationToken);
}

public class SearchBallTypesRequest : PaginationFilter, IRequest<PaginationResponse<BallTypeDto>>
{
    public bool? IsActive { get; set; }
}

public class SearchBallTypesSpec : EntitiesByPaginationFilterSpec<BallType, BallTypeDto>
{
    public SearchBallTypesSpec(SearchBallTypesRequest request) : base(request) =>
        Query.Where(x => !x.Deleted).Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue).OrderBy(x => x.DisplayOrder);
}

public class SearchBallTypesRequestHandler : IRequestHandler<SearchBallTypesRequest, PaginationResponse<BallTypeDto>>
{
    private readonly IReadRepository<BallType> _repo;
    public SearchBallTypesRequestHandler(IReadRepository<BallType> repo) => _repo = repo;
    public Task<PaginationResponse<BallTypeDto>> Handle(SearchBallTypesRequest request, CancellationToken cancellationToken) =>
        _repo.PaginatedListAsync(new SearchBallTypesSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}

// ==================== PITCH TYPE ====================
public class PitchTypeDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Surface { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class CreatePitchTypeRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Surface { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreatePitchTypeRequestValidator : CustomValidator<CreatePitchTypeRequest>
{
    public CreatePitchTypeRequestValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
}

public class CreatePitchTypeRequestHandler : IRequestHandler<CreatePitchTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<PitchType> _repo;
    public CreatePitchTypeRequestHandler(IRepositoryWithEvents<PitchType> repo) => _repo = repo;
    public async Task<Guid> Handle(CreatePitchTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = new PitchType(request.Name, request.Code, request.Surface, request.Description, request.DisplayOrder);
        await _repo.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdatePitchTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Surface { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdatePitchTypeRequestHandler : IRequestHandler<UpdatePitchTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<PitchType> _repo;
    public UpdatePitchTypeRequestHandler(IRepositoryWithEvents<PitchType> repo) => _repo = repo;
    public async Task<Guid> Handle(UpdatePitchTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"PitchType {request.Id} not found.");
        entity.Update(request.Name, request.Code, request.Surface, request.Description, request.DisplayOrder, request.IsActive);
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeletePitchTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeletePitchTypeRequest(Guid id) => Id = id;
}

public class DeletePitchTypeRequestHandler : IRequestHandler<DeletePitchTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<PitchType> _repo;
    public DeletePitchTypeRequestHandler(IRepositoryWithEvents<PitchType> repo) => _repo = repo;
    public async Task<Guid> Handle(DeletePitchTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"PitchType {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetPitchTypeRequest : IRequest<PitchTypeDto>
{
    public Guid Id { get; set; }
    public GetPitchTypeRequest(Guid id) => Id = id;
}

public class PitchTypeByIdSpec : Specification<PitchType, PitchTypeDto>, ISingleResultSpecification
{
    public PitchTypeByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetPitchTypeRequestHandler : IRequestHandler<GetPitchTypeRequest, PitchTypeDto>
{
    private readonly IReadRepository<PitchType> _repo;
    public GetPitchTypeRequestHandler(IReadRepository<PitchType> repo) => _repo = repo;
    public async Task<PitchTypeDto> Handle(GetPitchTypeRequest request, CancellationToken cancellationToken) =>
        await _repo.FirstOrDefaultAsync(new PitchTypeByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"PitchType {request.Id} not found.");
}

public class GetAllPitchTypesRequest : IRequest<List<PitchTypeDto>>
{
}

public class ActivePitchTypesSpec : Specification<PitchType, PitchTypeDto>
{
    public ActivePitchTypesSpec() => Query.Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name);
}

public class GetAllPitchTypesRequestHandler : IRequestHandler<GetAllPitchTypesRequest, List<PitchTypeDto>>
{
    private readonly IReadRepository<PitchType> _repo;
    public GetAllPitchTypesRequestHandler(IReadRepository<PitchType> repo) => _repo = repo;
    public Task<List<PitchTypeDto>> Handle(GetAllPitchTypesRequest request, CancellationToken cancellationToken) =>
        _repo.ListAsync(new ActivePitchTypesSpec(), cancellationToken);
}

public class SearchPitchTypesRequest : PaginationFilter, IRequest<PaginationResponse<PitchTypeDto>>
{
    public bool? IsActive { get; set; }
}

public class SearchPitchTypesSpec : EntitiesByPaginationFilterSpec<PitchType, PitchTypeDto>
{
    public SearchPitchTypesSpec(SearchPitchTypesRequest request) : base(request) =>
        Query.Where(x => !x.Deleted).Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue).OrderBy(x => x.DisplayOrder);
}

public class SearchPitchTypesRequestHandler : IRequestHandler<SearchPitchTypesRequest, PaginationResponse<PitchTypeDto>>
{
    private readonly IReadRepository<PitchType> _repo;
    public SearchPitchTypesRequestHandler(IReadRepository<PitchType> repo) => _repo = repo;
    public Task<PaginationResponse<PitchTypeDto>> Handle(SearchPitchTypesRequest request, CancellationToken cancellationToken) =>
        _repo.PaginatedListAsync(new SearchPitchTypesSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}

// ==================== MATCH TYPE ====================
public class MatchTypeDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int DefaultOvers { get; set; }
    public int MaxOversPerBowler { get; set; }
    public int PowerplayOvers { get; set; }
    public int BallsPerOver { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class CreateMatchTypeRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int DefaultOvers { get; set; } = 20;
    public int MaxOversPerBowler { get; set; } = 4;
    public int PowerplayOvers { get; set; } = 6;
    public int BallsPerOver { get; set; } = 6;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreateMatchTypeRequestValidator : CustomValidator<CreateMatchTypeRequest>
{
    public CreateMatchTypeRequestValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
}

public class CreateMatchTypeRequestHandler : IRequestHandler<CreateMatchTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchTypeMaster> _repo;
    public CreateMatchTypeRequestHandler(IRepositoryWithEvents<MatchTypeMaster> repo) => _repo = repo;
    public async Task<Guid> Handle(CreateMatchTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = new MatchTypeMaster(request.Name, request.Code, request.DefaultOvers, request.MaxOversPerBowler, request.PowerplayOvers, request.BallsPerOver, request.Description, request.DisplayOrder);
        await _repo.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateMatchTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int DefaultOvers { get; set; } = 20;
    public int MaxOversPerBowler { get; set; } = 4;
    public int PowerplayOvers { get; set; } = 6;
    public int BallsPerOver { get; set; } = 6;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateMatchTypeRequestHandler : IRequestHandler<UpdateMatchTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchTypeMaster> _repo;
    public UpdateMatchTypeRequestHandler(IRepositoryWithEvents<MatchTypeMaster> repo) => _repo = repo;
    public async Task<Guid> Handle(UpdateMatchTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"MatchTypeMaster {request.Id} not found.");
        entity.Update(request.Name, request.Code, request.DefaultOvers, request.MaxOversPerBowler, request.PowerplayOvers, request.BallsPerOver, request.Description, request.DisplayOrder, request.IsActive);
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteMatchTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteMatchTypeRequest(Guid id) => Id = id;
}

public class DeleteMatchTypeRequestHandler : IRequestHandler<DeleteMatchTypeRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchTypeMaster> _repo;
    public DeleteMatchTypeRequestHandler(IRepositoryWithEvents<MatchTypeMaster> repo) => _repo = repo;
    public async Task<Guid> Handle(DeleteMatchTypeRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"MatchTypeMaster {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repo.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetMatchTypeRequest : IRequest<MatchTypeDto>
{
    public Guid Id { get; set; }
    public GetMatchTypeRequest(Guid id) => Id = id;
}

public class MatchTypeByIdSpec : Specification<MatchTypeMaster, MatchTypeDto>, ISingleResultSpecification
{
    public MatchTypeByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetMatchTypeRequestHandler : IRequestHandler<GetMatchTypeRequest, MatchTypeDto>
{
    private readonly IReadRepository<MatchTypeMaster> _repo;
    public GetMatchTypeRequestHandler(IReadRepository<MatchTypeMaster> repo) => _repo = repo;
    public async Task<MatchTypeDto> Handle(GetMatchTypeRequest request, CancellationToken cancellationToken) =>
        await _repo.FirstOrDefaultAsync(new MatchTypeByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"MatchTypeMaster {request.Id} not found.");
}

public class GetAllMatchTypesRequest : IRequest<List<MatchTypeDto>>
{
}

public class ActiveMatchTypesSpec : Specification<MatchTypeMaster, MatchTypeDto>
{
    public ActiveMatchTypesSpec() => Query.Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name);
}

public class GetAllMatchTypesRequestHandler : IRequestHandler<GetAllMatchTypesRequest, List<MatchTypeDto>>
{
    private readonly IReadRepository<MatchTypeMaster> _repo;
    public GetAllMatchTypesRequestHandler(IReadRepository<MatchTypeMaster> repo) => _repo = repo;
    public Task<List<MatchTypeDto>> Handle(GetAllMatchTypesRequest request, CancellationToken cancellationToken) =>
        _repo.ListAsync(new ActiveMatchTypesSpec(), cancellationToken);
}

public class SearchMatchTypesRequest : PaginationFilter, IRequest<PaginationResponse<MatchTypeDto>>
{
    public bool? IsActive { get; set; }
}

public class SearchMatchTypesSpec : EntitiesByPaginationFilterSpec<MatchTypeMaster, MatchTypeDto>
{
    public SearchMatchTypesSpec(SearchMatchTypesRequest request) : base(request) =>
        Query.Where(x => !x.Deleted).Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue).OrderBy(x => x.DisplayOrder);
}

public class SearchMatchTypesRequestHandler : IRequestHandler<SearchMatchTypesRequest, PaginationResponse<MatchTypeDto>>
{
    private readonly IReadRepository<MatchTypeMaster> _repo;
    public SearchMatchTypesRequestHandler(IReadRepository<MatchTypeMaster> repo) => _repo = repo;
    public Task<PaginationResponse<MatchTypeDto>> Handle(SearchMatchTypesRequest request, CancellationToken cancellationToken) =>
        _repo.PaginatedListAsync(new SearchMatchTypesSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
