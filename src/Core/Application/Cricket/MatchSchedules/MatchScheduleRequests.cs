using FSH.WebApi.Domain.Cricket.MatchSchedules;

namespace FSH.WebApi.Application.Cricket.MatchSchedules;

public class MatchScheduleDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid? MatchId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid TeamAId { get; set; }
    public Guid TeamBId { get; set; }
    public Guid GroundId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? TimeSlotLabel { get; set; }
    public string? PitchNumber { get; set; }
    public string ScheduleStatus { get; set; } = string.Empty;
    public string? RescheduleReason { get; set; }
    public bool IsActive { get; set; }
}

public class CreateMatchScheduleRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid? MatchId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid TeamAId { get; set; }
    public Guid TeamBId { get; set; }
    public Guid GroundId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? TimeSlotLabel { get; set; }
    public string? PitchNumber { get; set; }
    public string ScheduleStatus { get; set; } = "Scheduled";
}

public class CreateMatchScheduleRequestValidator : CustomValidator<CreateMatchScheduleRequest>
{
    public CreateMatchScheduleRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.TeamAId).NotEmpty();
        RuleFor(x => x.TeamBId).NotEmpty();
        RuleFor(x => x.GroundId).NotEmpty();
    }
}

public class CreateMatchScheduleRequestHandler : IRequestHandler<CreateMatchScheduleRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchSchedule> _repository;
    public CreateMatchScheduleRequestHandler(IRepositoryWithEvents<MatchSchedule> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateMatchScheduleRequest request, CancellationToken cancellationToken)
    {
        var entity = new MatchSchedule(
            request.TournamentId,
            request.MatchId,
            request.TournamentGroupId,
            request.TournamentRoundId,
            request.TeamAId,
            request.TeamBId,
            request.GroundId,
            request.ScheduledDate,
            request.StartTime,
            request.EndTime,
            request.TimeSlotLabel,
            request.PitchNumber,
            request.ScheduleStatus);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class UpdateMatchScheduleRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid? MatchId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid TeamAId { get; set; }
    public Guid TeamBId { get; set; }
    public Guid GroundId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public string? TimeSlotLabel { get; set; }
    public string? PitchNumber { get; set; }
    public string ScheduleStatus { get; set; } = "Scheduled";
    public string? RescheduleReason { get; set; }
}

public class UpdateMatchScheduleRequestHandler : IRequestHandler<UpdateMatchScheduleRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchSchedule> _repository;
    public UpdateMatchScheduleRequestHandler(IRepositoryWithEvents<MatchSchedule> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateMatchScheduleRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchSchedule {request.Id} not found.");

        entity.Update(
            request.MatchId,
            request.TournamentGroupId,
            request.TournamentRoundId,
            request.TeamAId,
            request.TeamBId,
            request.GroundId,
            request.ScheduledDate,
            request.StartTime,
            request.EndTime,
            request.TimeSlotLabel,
            request.PitchNumber,
            request.ScheduleStatus,
            request.RescheduleReason);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class RescheduleMatchRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DateTime ScheduledDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public Guid? GroundId { get; set; }
    public string? Reason { get; set; }
}

public class RescheduleMatchRequestHandler : IRequestHandler<RescheduleMatchRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchSchedule> _repository;
    public RescheduleMatchRequestHandler(IRepositoryWithEvents<MatchSchedule> repository) => _repository = repository;

    public async Task<Guid> Handle(RescheduleMatchRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchSchedule {request.Id} not found.");

        entity.Reschedule(request.ScheduledDate, request.StartTime, request.EndTime, request.GroundId, request.Reason);
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteMatchScheduleRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteMatchScheduleRequest(Guid id) => Id = id;
}

public class DeleteMatchScheduleRequestHandler : IRequestHandler<DeleteMatchScheduleRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchSchedule> _repository;
    public DeleteMatchScheduleRequestHandler(IRepositoryWithEvents<MatchSchedule> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteMatchScheduleRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchSchedule {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetMatchScheduleRequest : IRequest<MatchScheduleDto>
{
    public Guid Id { get; set; }
    public GetMatchScheduleRequest(Guid id) => Id = id;
}

public class MatchScheduleByIdSpec : Specification<MatchSchedule, MatchScheduleDto>, ISingleResultSpecification
{
    public MatchScheduleByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetMatchScheduleRequestHandler : IRequestHandler<GetMatchScheduleRequest, MatchScheduleDto>
{
    private readonly IReadRepository<MatchSchedule> _repository;
    public GetMatchScheduleRequestHandler(IReadRepository<MatchSchedule> repository) => _repository = repository;

    public async Task<MatchScheduleDto> Handle(GetMatchScheduleRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new MatchScheduleByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"MatchSchedule {request.Id} not found.");
}

public class SearchMatchSchedulesRequest : PaginationFilter, IRequest<PaginationResponse<MatchScheduleDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid? TeamId { get; set; }
    public Guid? GroundId { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public string? ScheduleStatus { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchMatchSchedulesSpec : EntitiesByPaginationFilterSpec<MatchSchedule, MatchScheduleDto>
{
    public SearchMatchSchedulesSpec(SearchMatchSchedulesRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TournamentGroupId == request.TournamentGroupId, request.TournamentGroupId.HasValue)
            .Where(x => x.TournamentRoundId == request.TournamentRoundId, request.TournamentRoundId.HasValue)
            .Where(x => x.TeamAId == request.TeamId || x.TeamBId == request.TeamId, request.TeamId.HasValue)
            .Where(x => x.GroundId == request.GroundId, request.GroundId.HasValue)
            .Where(x => x.ScheduledDate.Date == request.ScheduledDate!.Value.Date, request.ScheduledDate.HasValue)
            .Where(x => x.ScheduleStatus == request.ScheduleStatus, !string.IsNullOrWhiteSpace(request.ScheduleStatus))
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.ScheduledDate)
            .ThenBy(x => x.StartTime);
    }
}

public class SearchMatchSchedulesRequestHandler : IRequestHandler<SearchMatchSchedulesRequest, PaginationResponse<MatchScheduleDto>>
{
    private readonly IReadRepository<MatchSchedule> _repository;
    public SearchMatchSchedulesRequestHandler(IReadRepository<MatchSchedule> repository) => _repository = repository;

    public Task<PaginationResponse<MatchScheduleDto>> Handle(SearchMatchSchedulesRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchMatchSchedulesSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
