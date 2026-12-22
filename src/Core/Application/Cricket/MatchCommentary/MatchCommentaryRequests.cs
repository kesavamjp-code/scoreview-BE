using MatchCommentaryEntity = FSH.WebApi.Domain.Cricket.MatchCommentary.MatchCommentary;

namespace FSH.WebApi.Application.Cricket.MatchCommentary;

public class MatchCommentaryDto : IDto
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public Guid? BallByBallId { get; set; }
    public int InningsNumber { get; set; }
    public int OverNumber { get; set; }
    public int BallNumber { get; set; }
    public string CommentaryText { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public bool IsHighlight { get; set; }
    public bool IsActive { get; set; }
}

public class CreateMatchCommentaryRequest : IRequest<Guid>
{
    public Guid MatchId { get; set; }
    public Guid? BallByBallId { get; set; }
    public int InningsNumber { get; set; }
    public int OverNumber { get; set; }
    public int BallNumber { get; set; }
    public string CommentaryText { get; set; } = string.Empty;
    public string EventType { get; set; } = "General";
    public bool IsHighlight { get; set; }
}

public class CreateMatchCommentaryRequestValidator : CustomValidator<CreateMatchCommentaryRequest>
{
    public CreateMatchCommentaryRequestValidator()
    {
        RuleFor(x => x.MatchId).NotEmpty();
        RuleFor(x => x.CommentaryText).NotEmpty().MaximumLength(1000);
    }
}

public class CreateMatchCommentaryRequestHandler : IRequestHandler<CreateMatchCommentaryRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchCommentaryEntity> _repository;
    public CreateMatchCommentaryRequestHandler(IRepositoryWithEvents<MatchCommentaryEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateMatchCommentaryRequest request, CancellationToken cancellationToken)
    {
        var entity = new MatchCommentaryEntity(
            request.MatchId,
            request.BallByBallId,
            request.InningsNumber,
            request.OverNumber,
            request.BallNumber,
            request.CommentaryText,
            request.EventType,
            request.IsHighlight);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateMatchCommentaryRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string CommentaryText { get; set; } = string.Empty;
    public string EventType { get; set; } = "General";
    public bool IsHighlight { get; set; }
}

public class UpdateMatchCommentaryRequestHandler : IRequestHandler<UpdateMatchCommentaryRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchCommentaryEntity> _repository;
    public UpdateMatchCommentaryRequestHandler(IRepositoryWithEvents<MatchCommentaryEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateMatchCommentaryRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchCommentary {request.Id} not found.");

        entity.Update(request.CommentaryText, request.EventType, request.IsHighlight);
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteMatchCommentaryRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteMatchCommentaryRequest(Guid id) => Id = id;
}

public class DeleteMatchCommentaryRequestHandler : IRequestHandler<DeleteMatchCommentaryRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchCommentaryEntity> _repository;
    public DeleteMatchCommentaryRequestHandler(IRepositoryWithEvents<MatchCommentaryEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteMatchCommentaryRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchCommentary {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetMatchCommentaryRequest : IRequest<MatchCommentaryDto>
{
    public Guid Id { get; set; }
    public GetMatchCommentaryRequest(Guid id) => Id = id;
}

public class MatchCommentaryByIdSpec : Specification<MatchCommentaryEntity, MatchCommentaryDto>, ISingleResultSpecification
{
    public MatchCommentaryByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetMatchCommentaryRequestHandler : IRequestHandler<GetMatchCommentaryRequest, MatchCommentaryDto>
{
    private readonly IReadRepository<MatchCommentaryEntity> _repository;
    public GetMatchCommentaryRequestHandler(IReadRepository<MatchCommentaryEntity> repository) => _repository = repository;

    public async Task<MatchCommentaryDto> Handle(GetMatchCommentaryRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new MatchCommentaryByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"MatchCommentary {request.Id} not found.");
}

public class SearchMatchCommentaryRequest : PaginationFilter, IRequest<PaginationResponse<MatchCommentaryDto>>
{
    public Guid? MatchId { get; set; }
    public int? InningsNumber { get; set; }
    public int? OverNumber { get; set; }
    public string? EventType { get; set; }
    public bool? IsHighlight { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchMatchCommentarySpec : EntitiesByPaginationFilterSpec<MatchCommentaryEntity, MatchCommentaryDto>
{
    public SearchMatchCommentarySpec(SearchMatchCommentaryRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.MatchId == request.MatchId, request.MatchId.HasValue)
            .Where(x => x.InningsNumber == request.InningsNumber, request.InningsNumber.HasValue)
            .Where(x => x.OverNumber == request.OverNumber, request.OverNumber.HasValue)
            .Where(x => x.EventType == request.EventType, !string.IsNullOrWhiteSpace(request.EventType))
            .Where(x => x.IsHighlight == request.IsHighlight, request.IsHighlight.HasValue)
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderByDescending(x => x.InningsNumber)
            .ThenByDescending(x => x.OverNumber)
            .ThenByDescending(x => x.BallNumber);
    }
}

public class SearchMatchCommentaryRequestHandler : IRequestHandler<SearchMatchCommentaryRequest, PaginationResponse<MatchCommentaryDto>>
{
    private readonly IReadRepository<MatchCommentaryEntity> _repository;
    public SearchMatchCommentaryRequestHandler(IReadRepository<MatchCommentaryEntity> repository) => _repository = repository;

    public Task<PaginationResponse<MatchCommentaryDto>> Handle(SearchMatchCommentaryRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchMatchCommentarySpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
