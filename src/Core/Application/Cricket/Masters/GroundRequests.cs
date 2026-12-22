using FSH.WebApi.Domain.Cricket.Masters;

namespace FSH.WebApi.Application.Cricket.Masters;

public class GroundDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string City { get; set; } = string.Empty;
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Address { get; set; }
    public string? Landmark { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int? SeatingCapacity { get; set; }
    public bool HasFloodLights { get; set; }
    public int PitchCount { get; set; }
    public Guid? PitchTypeId { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactMobile { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class CreateGroundRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string City { get; set; } = string.Empty;
    public string? State { get; set; }
    public string? Country { get; set; } = "India";
    public string? Address { get; set; }
    public string? Landmark { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int? SeatingCapacity { get; set; }
    public bool HasFloodLights { get; set; }
    public int PitchCount { get; set; } = 1;
    public Guid? PitchTypeId { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactMobile { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
}

public class CreateGroundRequestValidator : CustomValidator<CreateGroundRequest>
{
    public CreateGroundRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
    }
}

public class CreateGroundRequestHandler : IRequestHandler<CreateGroundRequest, Guid>
{
    private readonly IRepositoryWithEvents<Ground> _repository;
    public CreateGroundRequestHandler(IRepositoryWithEvents<Ground> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateGroundRequest request, CancellationToken cancellationToken)
    {
        var entity = new Ground(
            request.Name, request.Code, request.City, request.State, request.Country,
            request.Address, request.Landmark, request.Latitude, request.Longitude,
            request.SeatingCapacity, request.HasFloodLights, request.PitchCount,
            request.PitchTypeId, request.ContactPerson, request.ContactMobile,
            request.ImageUrl, request.Description);
        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateGroundRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string City { get; set; } = string.Empty;
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Address { get; set; }
    public string? Landmark { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int? SeatingCapacity { get; set; }
    public bool HasFloodLights { get; set; }
    public int PitchCount { get; set; } = 1;
    public Guid? PitchTypeId { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactMobile { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateGroundRequestHandler : IRequestHandler<UpdateGroundRequest, Guid>
{
    private readonly IRepositoryWithEvents<Ground> _repository;
    public UpdateGroundRequestHandler(IRepositoryWithEvents<Ground> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateGroundRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Ground {request.Id} not found.");
        entity.Update(
            request.Name, request.Code, request.City, request.State, request.Country,
            request.Address, request.Landmark, request.Latitude, request.Longitude,
            request.SeatingCapacity, request.HasFloodLights, request.PitchCount,
            request.PitchTypeId, request.ContactPerson, request.ContactMobile,
            request.ImageUrl, request.Description, request.IsActive);
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteGroundRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteGroundRequest(Guid id) => Id = id;
}

public class DeleteGroundRequestHandler : IRequestHandler<DeleteGroundRequest, Guid>
{
    private readonly IRepositoryWithEvents<Ground> _repository;
    public DeleteGroundRequestHandler(IRepositoryWithEvents<Ground> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteGroundRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Ground {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetGroundRequest : IRequest<GroundDto>
{
    public Guid Id { get; set; }
    public GetGroundRequest(Guid id) => Id = id;
}

public class GroundByIdSpec : Specification<Ground, GroundDto>, ISingleResultSpecification
{
    public GroundByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetGroundRequestHandler : IRequestHandler<GetGroundRequest, GroundDto>
{
    private readonly IReadRepository<Ground> _repository;
    public GetGroundRequestHandler(IReadRepository<Ground> repository) => _repository = repository;

    public async Task<GroundDto> Handle(GetGroundRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new GroundByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"Ground {request.Id} not found.");
}

public class GetAllGroundsRequest : IRequest<List<GroundDto>>
{
}

public class ActiveGroundsSpec : Specification<Ground, GroundDto>
{
    public ActiveGroundsSpec() => Query.Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.Name);
}

public class GetAllGroundsRequestHandler : IRequestHandler<GetAllGroundsRequest, List<GroundDto>>
{
    private readonly IReadRepository<Ground> _repository;
    public GetAllGroundsRequestHandler(IReadRepository<Ground> repository) => _repository = repository;

    public Task<List<GroundDto>> Handle(GetAllGroundsRequest request, CancellationToken cancellationToken) =>
        _repository.ListAsync(new ActiveGroundsSpec(), cancellationToken);
}

public class SearchGroundsRequest : PaginationFilter, IRequest<PaginationResponse<GroundDto>>
{
    public string? City { get; set; }
    public bool? HasFloodLights { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchGroundsSpec : EntitiesByPaginationFilterSpec<Ground, GroundDto>
{
    public SearchGroundsSpec(SearchGroundsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.City == request.City, !string.IsNullOrWhiteSpace(request.City))
            .Where(x => x.HasFloodLights == request.HasFloodLights, request.HasFloodLights.HasValue)
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.Name);
    }
}

public class SearchGroundsRequestHandler : IRequestHandler<SearchGroundsRequest, PaginationResponse<GroundDto>>
{
    private readonly IReadRepository<Ground> _repository;
    public SearchGroundsRequestHandler(IReadRepository<Ground> repository) => _repository = repository;

    public Task<PaginationResponse<GroundDto>> Handle(SearchGroundsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchGroundsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
