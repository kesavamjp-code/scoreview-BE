using FSH.WebApi.Domain.Cricket.TournamentGroupTeams;

namespace FSH.WebApi.Application.Cricket.TournamentGroupTeams;

public class TournamentGroupTeamDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid TournamentGroupId { get; set; }
    public Guid TeamId { get; set; }
    public int? SeedNumber { get; set; }
    public bool IsQualified { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentGroupTeamRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid TournamentGroupId { get; set; }
    public Guid TeamId { get; set; }
    public int? SeedNumber { get; set; }
    public bool IsQualified { get; set; }
}

public class CreateTournamentGroupTeamRequestValidator : CustomValidator<CreateTournamentGroupTeamRequest>
{
    public CreateTournamentGroupTeamRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.TournamentGroupId).NotEmpty();
        RuleFor(x => x.TeamId).NotEmpty();
    }
}

public class CreateTournamentGroupTeamRequestHandler : IRequestHandler<CreateTournamentGroupTeamRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentGroupTeam> _repository;
    public CreateTournamentGroupTeamRequestHandler(IRepositoryWithEvents<TournamentGroupTeam> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTournamentGroupTeamRequest request, CancellationToken cancellationToken)
    {
        var entity = new TournamentGroupTeam(
            request.TournamentId,
            request.TournamentGroupId,
            request.TeamId,
            request.SeedNumber,
            request.IsQualified);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateTournamentGroupTeamRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid TournamentGroupId { get; set; }
    public Guid TeamId { get; set; }
    public int? SeedNumber { get; set; }
    public bool IsQualified { get; set; }
}

public class UpdateTournamentGroupTeamRequestHandler : IRequestHandler<UpdateTournamentGroupTeamRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentGroupTeam> _repository;
    public UpdateTournamentGroupTeamRequestHandler(IRepositoryWithEvents<TournamentGroupTeam> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateTournamentGroupTeamRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentGroupTeam {request.Id} not found.");

        entity.Update(request.TournamentGroupId, request.TeamId, request.SeedNumber, request.IsQualified);
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentGroupTeamRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTournamentGroupTeamRequest(Guid id) => Id = id;
}

public class DeleteTournamentGroupTeamRequestHandler : IRequestHandler<DeleteTournamentGroupTeamRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentGroupTeam> _repository;
    public DeleteTournamentGroupTeamRequestHandler(IRepositoryWithEvents<TournamentGroupTeam> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteTournamentGroupTeamRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentGroupTeam {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentGroupTeamRequest : IRequest<TournamentGroupTeamDto>
{
    public Guid Id { get; set; }
    public GetTournamentGroupTeamRequest(Guid id) => Id = id;
}

public class TournamentGroupTeamByIdSpec : Specification<TournamentGroupTeam, TournamentGroupTeamDto>, ISingleResultSpecification
{
    public TournamentGroupTeamByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetTournamentGroupTeamRequestHandler : IRequestHandler<GetTournamentGroupTeamRequest, TournamentGroupTeamDto>
{
    private readonly IReadRepository<TournamentGroupTeam> _repository;
    public GetTournamentGroupTeamRequestHandler(IReadRepository<TournamentGroupTeam> repository) => _repository = repository;

    public async Task<TournamentGroupTeamDto> Handle(GetTournamentGroupTeamRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TournamentGroupTeamByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TournamentGroupTeam {request.Id} not found.");
}

public class SearchTournamentGroupTeamsRequest : PaginationFilter, IRequest<PaginationResponse<TournamentGroupTeamDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TeamId { get; set; }
    public bool? IsQualified { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchTournamentGroupTeamsSpec : EntitiesByPaginationFilterSpec<TournamentGroupTeam, TournamentGroupTeamDto>
{
    public SearchTournamentGroupTeamsSpec(SearchTournamentGroupTeamsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TournamentGroupId == request.TournamentGroupId, request.TournamentGroupId.HasValue)
            .Where(x => x.TeamId == request.TeamId, request.TeamId.HasValue)
            .Where(x => x.IsQualified == request.IsQualified, request.IsQualified.HasValue)
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.SeedNumber);
    }
}

public class SearchTournamentGroupTeamsRequestHandler : IRequestHandler<SearchTournamentGroupTeamsRequest, PaginationResponse<TournamentGroupTeamDto>>
{
    private readonly IReadRepository<TournamentGroupTeam> _repository;
    public SearchTournamentGroupTeamsRequestHandler(IReadRepository<TournamentGroupTeam> repository) => _repository = repository;

    public Task<PaginationResponse<TournamentGroupTeamDto>> Handle(SearchTournamentGroupTeamsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentGroupTeamsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
