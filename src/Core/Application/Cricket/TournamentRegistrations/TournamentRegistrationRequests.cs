using FSH.WebApi.Domain.Cricket.TournamentRegistrations;
using FSH.WebApi.Domain.Cricket.TournamentTeams;

namespace FSH.WebApi.Application.Cricket.TournamentRegistrations;

public class TournamentRegistrationDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid TeamId { get; set; }
    public string? RegisteredByUserId { get; set; }
    public string RegistrationSource { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedOn { get; set; }
    public string? RejectionReason { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactMobile { get; set; }
    public string? ContactEmail { get; set; }
    public bool EntryFeePaid { get; set; }
    public decimal? EntryFeeAmount { get; set; }
    public string? PaymentReference { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentRegistrationRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid TeamId { get; set; }
    public string? RegistrationSource { get; set; } = "Self";
    public string? ContactPerson { get; set; }
    public string? ContactMobile { get; set; }
    public string? ContactEmail { get; set; }
    public bool EntryFeePaid { get; set; }
    public decimal? EntryFeeAmount { get; set; }
    public string? PaymentReference { get; set; }
    public string? Remarks { get; set; }
    public bool AutoApprove { get; set; }
}

public class CreateTournamentRegistrationRequestValidator : CustomValidator<CreateTournamentRegistrationRequest>
{
    public CreateTournamentRegistrationRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.TeamId).NotEmpty();
    }
}

public class CreateTournamentRegistrationRequestHandler : IRequestHandler<CreateTournamentRegistrationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRegistration> _repository;
    private readonly IRepositoryWithEvents<TournamentTeam> _tournamentTeamRepository;
    private readonly ICurrentUser _currentUser;

    public CreateTournamentRegistrationRequestHandler(
        IRepositoryWithEvents<TournamentRegistration> repository,
        IRepositoryWithEvents<TournamentTeam> tournamentTeamRepository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _tournamentTeamRepository = tournamentTeamRepository;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateTournamentRegistrationRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.GetUserId();
        string? registeredBy = userId == Guid.Empty ? null : userId.ToString();
        string initialStatus = request.AutoApprove ? "Approved" : "Pending";

        var entity = new TournamentRegistration(
            request.TournamentId,
            request.TeamId,
            registeredBy,
            request.RegistrationSource ?? "Self",
            request.ContactPerson,
            request.ContactMobile,
            request.ContactEmail,
            request.EntryFeePaid,
            request.EntryFeeAmount,
            request.PaymentReference,
            request.Remarks,
            initialStatus);

        if (request.AutoApprove)
        {
            entity.Approve(registeredBy, request.Remarks);
            await EnsureTournamentTeamAsync(request.TournamentId, request.TeamId, cancellationToken);
        }

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }

    private async Task EnsureTournamentTeamAsync(Guid tournamentId, Guid teamId, CancellationToken cancellationToken)
    {
        var existing = await _tournamentTeamRepository.FirstOrDefaultAsync(
            new TournamentTeamByTournamentAndTeamSpec(tournamentId, teamId),
            cancellationToken);

        if (existing is null)
        {
            await _tournamentTeamRepository.AddAsync(new TournamentTeam(tournamentId, teamId), cancellationToken);
        }
    }
}

public class TournamentTeamByTournamentAndTeamSpec : Specification<TournamentTeam>, ISingleResultSpecification
{
    public TournamentTeamByTournamentAndTeamSpec(Guid tournamentId, Guid teamId)
    {
        Query.Where(x => x.TournamentId == tournamentId && x.TeamId == teamId && !x.Deleted);
    }
}

public class UpdateTournamentRegistrationRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactMobile { get; set; }
    public string? ContactEmail { get; set; }
    public bool EntryFeePaid { get; set; }
    public decimal? EntryFeeAmount { get; set; }
    public string? PaymentReference { get; set; }
    public string? Remarks { get; set; }
    public string? Status { get; set; }
}

public class UpdateTournamentRegistrationRequestHandler : IRequestHandler<UpdateTournamentRegistrationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRegistration> _repository;

    public UpdateTournamentRegistrationRequestHandler(IRepositoryWithEvents<TournamentRegistration> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(UpdateTournamentRegistrationRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRegistration {request.Id} not found.");

        entity.Update(
            request.ContactPerson,
            request.ContactMobile,
            request.ContactEmail,
            request.EntryFeePaid,
            request.EntryFeeAmount,
            request.PaymentReference,
            request.Remarks,
            request.Status);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class ApproveTournamentRegistrationRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string? Remarks { get; set; }

    public ApproveTournamentRegistrationRequest(Guid id, string? remarks = null)
    {
        Id = id;
        Remarks = remarks;
    }
}

public class ApproveTournamentRegistrationRequestHandler : IRequestHandler<ApproveTournamentRegistrationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRegistration> _repository;
    private readonly IRepositoryWithEvents<TournamentTeam> _tournamentTeamRepository;
    private readonly ICurrentUser _currentUser;

    public ApproveTournamentRegistrationRequestHandler(
        IRepositoryWithEvents<TournamentRegistration> repository,
        IRepositoryWithEvents<TournamentTeam> tournamentTeamRepository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _tournamentTeamRepository = tournamentTeamRepository;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(ApproveTournamentRegistrationRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRegistration {request.Id} not found.");

        var userId = _currentUser.GetUserId();
        entity.Approve(userId == Guid.Empty ? null : userId.ToString(), request.Remarks);
        await _repository.UpdateAsync(entity, cancellationToken);

        var existingTeam = await _tournamentTeamRepository.FirstOrDefaultAsync(
            new TournamentTeamByTournamentAndTeamSpec(entity.TournamentId, entity.TeamId),
            cancellationToken);

        if (existingTeam is null)
        {
            await _tournamentTeamRepository.AddAsync(
                new TournamentTeam(entity.TournamentId, entity.TeamId),
                cancellationToken);
        }

        return entity.Id;
    }
}

public class RejectTournamentRegistrationRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string? Reason { get; set; }

    public RejectTournamentRegistrationRequest(Guid id, string? reason = null)
    {
        Id = id;
        Reason = reason;
    }
}

public class RejectTournamentRegistrationRequestHandler : IRequestHandler<RejectTournamentRegistrationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRegistration> _repository;
    private readonly ICurrentUser _currentUser;

    public RejectTournamentRegistrationRequestHandler(
        IRepositoryWithEvents<TournamentRegistration> repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(RejectTournamentRegistrationRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRegistration {request.Id} not found.");

        var userId = _currentUser.GetUserId();
        entity.Reject(userId == Guid.Empty ? null : userId.ToString(), request.Reason);
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentRegistrationRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public DeleteTournamentRegistrationRequest(Guid id) => Id = id;
}

public class DeleteTournamentRegistrationRequestHandler : IRequestHandler<DeleteTournamentRegistrationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentRegistration> _repository;

    public DeleteTournamentRegistrationRequestHandler(IRepositoryWithEvents<TournamentRegistration> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(DeleteTournamentRegistrationRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TournamentRegistration {request.Id} not found.");

        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentRegistrationRequest : IRequest<TournamentRegistrationDto>
{
    public Guid Id { get; set; }

    public GetTournamentRegistrationRequest(Guid id) => Id = id;
}

public class TournamentRegistrationByIdSpec : Specification<TournamentRegistration, TournamentRegistrationDto>, ISingleResultSpecification
{
    public TournamentRegistrationByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetTournamentRegistrationRequestHandler : IRequestHandler<GetTournamentRegistrationRequest, TournamentRegistrationDto>
{
    private readonly IReadRepository<TournamentRegistration> _repository;

    public GetTournamentRegistrationRequestHandler(IReadRepository<TournamentRegistration> repository)
    {
        _repository = repository;
    }

    public async Task<TournamentRegistrationDto> Handle(GetTournamentRegistrationRequest request, CancellationToken cancellationToken)
    {
        var result = await _repository.FirstOrDefaultAsync(new TournamentRegistrationByIdSpec(request.Id), cancellationToken);
        return result ?? throw new NotFoundException($"TournamentRegistration {request.Id} not found.");
    }
}

public class SearchTournamentRegistrationsRequest : PaginationFilter, IRequest<PaginationResponse<TournamentRegistrationDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? TeamId { get; set; }
    public string? Status { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchTournamentRegistrationsSpec : EntitiesByPaginationFilterSpec<TournamentRegistration, TournamentRegistrationDto>
{
    public SearchTournamentRegistrationsSpec(SearchTournamentRegistrationsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TeamId == request.TeamId, request.TeamId.HasValue)
            .Where(x => x.Status == request.Status, !string.IsNullOrWhiteSpace(request.Status))
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderByDescending(x => x.RegistrationDate);
    }
}

public class SearchTournamentRegistrationsRequestHandler : IRequestHandler<SearchTournamentRegistrationsRequest, PaginationResponse<TournamentRegistrationDto>>
{
    private readonly IReadRepository<TournamentRegistration> _repository;

    public SearchTournamentRegistrationsRequestHandler(IReadRepository<TournamentRegistration> repository)
    {
        _repository = repository;
    }

    public Task<PaginationResponse<TournamentRegistrationDto>> Handle(SearchTournamentRegistrationsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentRegistrationsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
