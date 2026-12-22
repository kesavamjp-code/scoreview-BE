using FSH.WebApi.Domain.Cricket.TeamSlotBookings;
using FSH.WebApi.Domain.Cricket.TeamSlots;

namespace FSH.WebApi.Application.Cricket.TeamSlotBookings;

public class TeamSlotBookingDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid TeamSlotId { get; set; }
    public Guid? TournamentRegistrationId { get; set; }
    public Guid TeamId { get; set; }
    public int SlotNumber { get; set; }
    public DateTime BookingDate { get; set; }
    public string BookingStatus { get; set; } = string.Empty;
    public string? BookedBy { get; set; }
    public decimal? AmountPaid { get; set; }
    public string? PaymentReference { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTeamSlotBookingRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid TeamSlotId { get; set; }
    public Guid? TournamentRegistrationId { get; set; }
    public Guid TeamId { get; set; }
    public int SlotNumber { get; set; }
    public string BookingStatus { get; set; } = "Confirmed";
    public decimal? AmountPaid { get; set; }
    public string? PaymentReference { get; set; }
    public string? Remarks { get; set; }
}

public class CreateTeamSlotBookingRequestValidator : CustomValidator<CreateTeamSlotBookingRequest>
{
    public CreateTeamSlotBookingRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.TeamSlotId).NotEmpty();
        RuleFor(x => x.TeamId).NotEmpty();
    }
}

public class CreateTeamSlotBookingRequestHandler : IRequestHandler<CreateTeamSlotBookingRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlotBooking> _repository;
    private readonly IRepositoryWithEvents<TeamSlot> _slotRepository;
    private readonly ICurrentUser _currentUser;

    public CreateTeamSlotBookingRequestHandler(
        IRepositoryWithEvents<TeamSlotBooking> repository,
        IRepositoryWithEvents<TeamSlot> slotRepository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _slotRepository = slotRepository;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateTeamSlotBookingRequest request, CancellationToken cancellationToken)
    {
        var slot = await _slotRepository.GetByIdAsync(request.TeamSlotId, cancellationToken);
        _ = slot ?? throw new NotFoundException($"TeamSlot {request.TeamSlotId} not found.");

        int slotNumber = request.SlotNumber > 0 ? request.SlotNumber : slot.BookedSlots + 1;
        var userId = _currentUser.GetUserId();
        string? bookedBy = userId == Guid.Empty ? null : userId.ToString();

        var entity = new TeamSlotBooking(
            request.TournamentId,
            request.TeamSlotId,
            request.TournamentRegistrationId,
            request.TeamId,
            slotNumber,
            request.BookingStatus,
            bookedBy,
            request.AmountPaid,
            request.PaymentReference,
            request.Remarks);

        await _repository.AddAsync(entity, cancellationToken);

        if (string.Equals(entity.BookingStatus, "Confirmed", StringComparison.OrdinalIgnoreCase))
        {
            slot.IncrementBookedSlots();
            await _slotRepository.UpdateAsync(slot, cancellationToken);
        }

        return entity.Id;
    }
}

public class UpdateTeamSlotBookingRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public int SlotNumber { get; set; }
    public string BookingStatus { get; set; } = "Confirmed";
    public decimal? AmountPaid { get; set; }
    public string? PaymentReference { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateTeamSlotBookingRequestHandler : IRequestHandler<UpdateTeamSlotBookingRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlotBooking> _repository;
    private readonly IRepositoryWithEvents<TeamSlot> _slotRepository;

    public UpdateTeamSlotBookingRequestHandler(
        IRepositoryWithEvents<TeamSlotBooking> repository,
        IRepositoryWithEvents<TeamSlot> slotRepository)
    {
        _repository = repository;
        _slotRepository = slotRepository;
    }

    public async Task<Guid> Handle(UpdateTeamSlotBookingRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TeamSlotBooking {request.Id} not found.");

        bool wasConfirmed = string.Equals(entity.BookingStatus, "Confirmed", StringComparison.OrdinalIgnoreCase);
        entity.Update(request.SlotNumber, request.BookingStatus, request.AmountPaid, request.PaymentReference, request.Remarks);
        await _repository.UpdateAsync(entity, cancellationToken);

        bool isConfirmed = string.Equals(entity.BookingStatus, "Confirmed", StringComparison.OrdinalIgnoreCase);
        if (wasConfirmed != isConfirmed)
        {
            var slot = await _slotRepository.GetByIdAsync(entity.TeamSlotId, cancellationToken);
            if (slot is not null)
            {
                if (isConfirmed) slot.IncrementBookedSlots();
                else slot.DecrementBookedSlots();
                await _slotRepository.UpdateAsync(slot, cancellationToken);
            }
        }

        return entity.Id;
    }
}

public class ConfirmTeamSlotBookingRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string? PaymentReference { get; set; }
    public decimal? AmountPaid { get; set; }
}

public class ConfirmTeamSlotBookingRequestHandler : IRequestHandler<ConfirmTeamSlotBookingRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlotBooking> _repository;
    private readonly IRepositoryWithEvents<TeamSlot> _slotRepository;

    public ConfirmTeamSlotBookingRequestHandler(
        IRepositoryWithEvents<TeamSlotBooking> repository,
        IRepositoryWithEvents<TeamSlot> slotRepository)
    {
        _repository = repository;
        _slotRepository = slotRepository;
    }

    public async Task<Guid> Handle(ConfirmTeamSlotBookingRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TeamSlotBooking {request.Id} not found.");

        bool wasConfirmed = string.Equals(entity.BookingStatus, "Confirmed", StringComparison.OrdinalIgnoreCase);
        entity.Confirm(request.PaymentReference, request.AmountPaid);
        await _repository.UpdateAsync(entity, cancellationToken);

        if (!wasConfirmed)
        {
            var slot = await _slotRepository.GetByIdAsync(entity.TeamSlotId, cancellationToken);
            if (slot is not null)
            {
                slot.IncrementBookedSlots();
                await _slotRepository.UpdateAsync(slot, cancellationToken);
            }
        }

        return entity.Id;
    }
}

public class CancelTeamSlotBookingRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string? Remarks { get; set; }
}

public class CancelTeamSlotBookingRequestHandler : IRequestHandler<CancelTeamSlotBookingRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlotBooking> _repository;
    private readonly IRepositoryWithEvents<TeamSlot> _slotRepository;

    public CancelTeamSlotBookingRequestHandler(
        IRepositoryWithEvents<TeamSlotBooking> repository,
        IRepositoryWithEvents<TeamSlot> slotRepository)
    {
        _repository = repository;
        _slotRepository = slotRepository;
    }

    public async Task<Guid> Handle(CancelTeamSlotBookingRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TeamSlotBooking {request.Id} not found.");

        bool wasConfirmed = string.Equals(entity.BookingStatus, "Confirmed", StringComparison.OrdinalIgnoreCase);
        entity.Cancel(request.Remarks);
        await _repository.UpdateAsync(entity, cancellationToken);

        if (wasConfirmed)
        {
            var slot = await _slotRepository.GetByIdAsync(entity.TeamSlotId, cancellationToken);
            if (slot is not null)
            {
                slot.DecrementBookedSlots();
                await _slotRepository.UpdateAsync(slot, cancellationToken);
            }
        }

        return entity.Id;
    }
}

public class DeleteTeamSlotBookingRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTeamSlotBookingRequest(Guid id) => Id = id;
}

public class DeleteTeamSlotBookingRequestHandler : IRequestHandler<DeleteTeamSlotBookingRequest, Guid>
{
    private readonly IRepositoryWithEvents<TeamSlotBooking> _repository;
    private readonly IRepositoryWithEvents<TeamSlot> _slotRepository;

    public DeleteTeamSlotBookingRequestHandler(
        IRepositoryWithEvents<TeamSlotBooking> repository,
        IRepositoryWithEvents<TeamSlot> slotRepository)
    {
        _repository = repository;
        _slotRepository = slotRepository;
    }

    public async Task<Guid> Handle(DeleteTeamSlotBookingRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"TeamSlotBooking {request.Id} not found.");

        bool wasConfirmed = string.Equals(entity.BookingStatus, "Confirmed", StringComparison.OrdinalIgnoreCase);
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);

        if (wasConfirmed)
        {
            var slot = await _slotRepository.GetByIdAsync(entity.TeamSlotId, cancellationToken);
            if (slot is not null)
            {
                slot.DecrementBookedSlots();
                await _slotRepository.UpdateAsync(slot, cancellationToken);
            }
        }

        return entity.Id;
    }
}

public class GetTeamSlotBookingRequest : IRequest<TeamSlotBookingDto>
{
    public Guid Id { get; set; }
    public GetTeamSlotBookingRequest(Guid id) => Id = id;
}

public class TeamSlotBookingByIdSpec : Specification<TeamSlotBooking, TeamSlotBookingDto>, ISingleResultSpecification
{
    public TeamSlotBookingByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetTeamSlotBookingRequestHandler : IRequestHandler<GetTeamSlotBookingRequest, TeamSlotBookingDto>
{
    private readonly IReadRepository<TeamSlotBooking> _repository;
    public GetTeamSlotBookingRequestHandler(IReadRepository<TeamSlotBooking> repository) => _repository = repository;

    public async Task<TeamSlotBookingDto> Handle(GetTeamSlotBookingRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TeamSlotBookingByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TeamSlotBooking {request.Id} not found.");
}

public class SearchTeamSlotBookingsRequest : PaginationFilter, IRequest<PaginationResponse<TeamSlotBookingDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? TeamSlotId { get; set; }
    public Guid? TeamId { get; set; }
    public string? BookingStatus { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchTeamSlotBookingsSpec : EntitiesByPaginationFilterSpec<TeamSlotBooking, TeamSlotBookingDto>
{
    public SearchTeamSlotBookingsSpec(SearchTeamSlotBookingsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TeamSlotId == request.TeamSlotId, request.TeamSlotId.HasValue)
            .Where(x => x.TeamId == request.TeamId, request.TeamId.HasValue)
            .Where(x => x.BookingStatus == request.BookingStatus, !string.IsNullOrWhiteSpace(request.BookingStatus))
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.SlotNumber);
    }
}

public class SearchTeamSlotBookingsRequestHandler : IRequestHandler<SearchTeamSlotBookingsRequest, PaginationResponse<TeamSlotBookingDto>>
{
    private readonly IReadRepository<TeamSlotBooking> _repository;
    public SearchTeamSlotBookingsRequestHandler(IReadRepository<TeamSlotBooking> repository) => _repository = repository;

    public Task<PaginationResponse<TeamSlotBookingDto>> Handle(SearchTeamSlotBookingsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTeamSlotBookingsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
