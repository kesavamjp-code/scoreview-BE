using FSH.WebApi.Domain.Cricket.TeamSlots;

namespace FSH.WebApi.Application.Cricket.TeamSlots;

public class TeamSlotDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public int TotalSlots { get; set; }
    public int BookedSlots { get; set; }
    public int ReservedSlots { get; set; }
    public int AvailableSlots { get; set; }
    public DateTime? RegistrationOpenDate { get; set; }
    public DateTime? RegistrationCloseDate { get; set; }
    public decimal EntryFee { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string SlotStatus { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTeamSlotRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public int TotalSlots { get; set; }
    public int ReservedSlots { get; set; }
    public DateTime? RegistrationOpenDate { get; set; }
    public DateTime? RegistrationCloseDate { get; set; }
    public decimal EntryFee { get; set; }
    public string Currency { get; set; } = "INR";
    public string SlotStatus { get; set; } = "Open";
    public string? Notes { get; set; }
}

public class CreateTeamSlotRequestValidator : CustomValidator<CreateTeamSlotRequest>
{
    public CreateTeamSlotRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.TotalSlots).GreaterThanOrEqualTo(0);
    }
}

public class CreateTeamSlotRequestHandler : IRequestHandler<CreateTeamSlotRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlot> _repository;

    public CreateTeamSlotRequestHandler(IRepositoryWithEvents<TeamSlot> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTeamSlotRequest request, CancellationToken cancellationToken)
    {
        var entity = new TeamSlot(
            request.TournamentId,
            request.TotalSlots,
            request.ReservedSlots,
            request.RegistrationOpenDate,
            request.RegistrationCloseDate,
            request.EntryFee,
            request.Currency,
            request.SlotStatus,
            request.Notes);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateTeamSlotRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public int TotalSlots { get; set; }
    public int ReservedSlots { get; set; }
    public DateTime? RegistrationOpenDate { get; set; }
    public DateTime? RegistrationCloseDate { get; set; }
    public decimal EntryFee { get; set; }
    public string Currency { get; set; } = "INR";
    public string SlotStatus { get; set; } = "Open";
    public string? Notes { get; set; }
}

public class UpdateTeamSlotRequestHandler : IRequestHandler<UpdateTeamSlotRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlot> _repository;

    public UpdateTeamSlotRequestHandler(IRepositoryWithEvents<TeamSlot> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateTeamSlotRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TeamSlot {request.Id} not found.");

        entity.Update(
            request.TotalSlots,
            request.ReservedSlots,
            request.RegistrationOpenDate,
            request.RegistrationCloseDate,
            request.EntryFee,
            request.Currency,
            request.SlotStatus,
            request.Notes);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTeamSlotRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTeamSlotRequest(Guid id) => Id = id;
}

public class DeleteTeamSlotRequestHandler : IRequestHandler<DeleteTeamSlotRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlot> _repository;

    public DeleteTeamSlotRequestHandler(IRepositoryWithEvents<TeamSlot> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteTeamSlotRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TeamSlot {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTeamSlotRequest : IRequest<TeamSlotDto>
{
    public Guid Id { get; set; }
    public GetTeamSlotRequest(Guid id) => Id = id;
}

public class GetTeamSlotByTournamentRequest : IRequest<TeamSlotDto>
{
    public Guid TournamentId { get; set; }
    public GetTeamSlotByTournamentRequest(Guid tournamentId) => TournamentId = tournamentId;
}

public class TeamSlotByIdSpec : Specification<TeamSlot, TeamSlotDto>, ISingleResultSpecification
{
    public TeamSlotByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class TeamSlotByTournamentSpec : Specification<TeamSlot, TeamSlotDto>, ISingleResultSpecification
{
    public TeamSlotByTournamentSpec(Guid tournamentId) => Query.Where(x => x.TournamentId == tournamentId && !x.Deleted);
}

public class GetTeamSlotRequestHandler : IRequestHandler<GetTeamSlotRequest, TeamSlotDto>
{
    private readonly IReadRepository<TeamSlot> _repository;
    public GetTeamSlotRequestHandler(IReadRepository<TeamSlot> repository) => _repository = repository;

    public async Task<TeamSlotDto> Handle(GetTeamSlotRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TeamSlotByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TeamSlot {request.Id} not found.");
}

public class GetTeamSlotByTournamentRequestHandler : IRequestHandler<GetTeamSlotByTournamentRequest, TeamSlotDto>
{
    private readonly IReadRepository<TeamSlot> _repository;
    public GetTeamSlotByTournamentRequestHandler(IReadRepository<TeamSlot> repository) => _repository = repository;

    public async Task<TeamSlotDto> Handle(GetTeamSlotByTournamentRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TeamSlotByTournamentSpec(request.TournamentId), cancellationToken)
        ?? throw new NotFoundException($"TeamSlot for Tournament {request.TournamentId} not found.");
}

public class SearchTeamSlotsRequest : PaginationFilter, IRequest<PaginationResponse<TeamSlotDto>>
{
    public Guid? TournamentId { get; set; }
    public string? SlotStatus { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchTeamSlotsSpec : EntitiesByPaginationFilterSpec<TeamSlot, TeamSlotDto>
{
    public SearchTeamSlotsSpec(SearchTeamSlotsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.SlotStatus == request.SlotStatus, !string.IsNullOrWhiteSpace(request.SlotStatus))
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue);
    }
}

public class SearchTeamSlotsRequestHandler : IRequestHandler<SearchTeamSlotsRequest, PaginationResponse<TeamSlotDto>>
{
    private readonly IReadRepository<TeamSlot> _repository;
    public SearchTeamSlotsRequestHandler(IReadRepository<TeamSlot> repository) => _repository = repository;

    public Task<PaginationResponse<TeamSlotDto>> Handle(SearchTeamSlotsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTeamSlotsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
