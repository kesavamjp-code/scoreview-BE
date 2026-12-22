using FSH.WebApi.Application.Cricket.TournamentPointsTable;
using FSH.WebApi.Domain.Cricket.TournamentGroupTeams;
using TournamentQualificationEntity = FSH.WebApi.Domain.Cricket.TournamentQualification.TournamentQualification;

namespace FSH.WebApi.Application.Cricket.TournamentQualification;

public class TournamentQualificationDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid? FromRoundId { get; set; }
    public Guid? FromGroupId { get; set; }
    public Guid? ToRoundId { get; set; }
    public Guid TeamId { get; set; }
    public int QualificationPosition { get; set; }
    public string QualificationStatus { get; set; } = string.Empty;
    public DateTime QualifiedOn { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTournamentQualificationRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid? FromRoundId { get; set; }
    public Guid? FromGroupId { get; set; }
    public Guid? ToRoundId { get; set; }
    public Guid TeamId { get; set; }
    public int QualificationPosition { get; set; } = 1;
    public string QualificationStatus { get; set; } = "Qualified";
    public string? Remarks { get; set; }
}

public class CreateTournamentQualificationRequestHandler : IRequestHandler<CreateTournamentQualificationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentQualificationEntity> _repository;
    public CreateTournamentQualificationRequestHandler(IRepositoryWithEvents<TournamentQualificationEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTournamentQualificationRequest request, CancellationToken cancellationToken)
    {
        var entity = new TournamentQualificationEntity(
            request.TournamentId,
            request.FromRoundId,
            request.FromGroupId,
            request.ToRoundId,
            request.TeamId,
            request.QualificationPosition,
            request.QualificationStatus,
            request.Remarks);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GenerateTournamentQualificationsRequest : IRequest<List<TournamentQualificationDto>>
{
    public Guid TournamentId { get; set; }
    public Guid? ToRoundId { get; set; }
    public int? OverrideQualifyCount { get; set; }
}

public class GenerateTournamentQualificationsRequestHandler : IRequestHandler<GenerateTournamentQualificationsRequest, List<TournamentQualificationDto>>
{
    private readonly IPointsTableService _pointsTableService;
    private readonly IRepositoryWithEvents<TournamentQualificationEntity> _qualificationRepo;
    private readonly IRepositoryWithEvents<TournamentGroupTeam> _groupTeamRepo;

    public GenerateTournamentQualificationsRequestHandler(
        IPointsTableService pointsTableService,
        IRepositoryWithEvents<TournamentQualificationEntity> qualificationRepo,
        IRepositoryWithEvents<TournamentGroupTeam> groupTeamRepo)
    {
        _pointsTableService = pointsTableService;
        _qualificationRepo = qualificationRepo;
        _groupTeamRepo = groupTeamRepo;
    }

    public async Task<List<TournamentQualificationDto>> Handle(GenerateTournamentQualificationsRequest request, CancellationToken cancellationToken)
    {
        var tables = await _pointsTableService.RecalculateAsync(request.TournamentId, cancellationToken);
        var existing = (await _qualificationRepo.ListAsync(cancellationToken))
            .Where(q => !q.Deleted && q.TournamentId == request.TournamentId)
            .ToList();
        var groupTeams = (await _groupTeamRepo.ListAsync(cancellationToken))
            .Where(gt => !gt.Deleted && gt.TournamentId == request.TournamentId)
            .ToList();

        var results = new List<TournamentQualificationDto>();
        foreach (var group in tables)
        {
            foreach (var row in group.Standings)
            {
                bool qualifies = request.OverrideQualifyCount.HasValue
                    ? row.Rank <= request.OverrideQualifyCount.Value
                    : row.IsQualified;
                string status = qualifies ? "Qualified" : "Eliminated";

                var existingRow = existing.FirstOrDefault(e => e.FromGroupId == group.GroupId && e.TeamId == row.TeamId);
                if (existingRow is null)
                {
                    existingRow = new TournamentQualificationEntity(
                        request.TournamentId,
                        row.TournamentRoundId,
                        group.GroupId,
                        request.ToRoundId,
                        row.TeamId,
                        row.Rank,
                        status,
                        $"Auto-generated from {group.GroupName} standings (Rank {row.Rank}, Pts {row.Points}, NRR {row.NetRunRate}).");
                    await _qualificationRepo.AddAsync(existingRow, cancellationToken);
                    existing.Add(existingRow);
                }
                else
                {
                    existingRow.Update(
                        row.TournamentRoundId,
                        group.GroupId,
                        request.ToRoundId,
                        row.Rank,
                        status,
                        $"Updated from {group.GroupName} standings (Rank {row.Rank}, Pts {row.Points}, NRR {row.NetRunRate}).");
                    await _qualificationRepo.UpdateAsync(existingRow, cancellationToken);
                }

                var gt = groupTeams.FirstOrDefault(x => x.TournamentGroupId == group.GroupId && x.TeamId == row.TeamId);
                if (gt is not null && gt.IsQualified != qualifies)
                {
                    gt.SetQualified(qualifies);
                    await _groupTeamRepo.UpdateAsync(gt, cancellationToken);
                }

                results.Add(new TournamentQualificationDto
                {
                    Id = existingRow.Id,
                    TournamentId = existingRow.TournamentId,
                    FromRoundId = existingRow.FromRoundId,
                    FromGroupId = existingRow.FromGroupId,
                    ToRoundId = existingRow.ToRoundId,
                    TeamId = existingRow.TeamId,
                    QualificationPosition = existingRow.QualificationPosition,
                    QualificationStatus = existingRow.QualificationStatus,
                    QualifiedOn = existingRow.QualifiedOn,
                    Remarks = existingRow.Remarks,
                    IsActive = existingRow.IsActive
                });
            }
        }

        return results;
    }
}

public class UpdateTournamentQualificationRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid? FromRoundId { get; set; }
    public Guid? FromGroupId { get; set; }
    public Guid? ToRoundId { get; set; }
    public int QualificationPosition { get; set; }
    public string QualificationStatus { get; set; } = "Qualified";
    public string? Remarks { get; set; }
}

public class UpdateTournamentQualificationRequestHandler : IRequestHandler<UpdateTournamentQualificationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentQualificationEntity> _repository;
    public UpdateTournamentQualificationRequestHandler(IRepositoryWithEvents<TournamentQualificationEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateTournamentQualificationRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"TournamentQualification {request.Id} not found.");
        entity.Update(request.FromRoundId, request.FromGroupId, request.ToRoundId, request.QualificationPosition, request.QualificationStatus, request.Remarks);
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteTournamentQualificationRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteTournamentQualificationRequest(Guid id) => Id = id;
}

public class DeleteTournamentQualificationRequestHandler : IRequestHandler<DeleteTournamentQualificationRequest, Guid>
{
    private readonly IRepositoryWithEvents<TournamentQualificationEntity> _repository;
    public DeleteTournamentQualificationRequestHandler(IRepositoryWithEvents<TournamentQualificationEntity> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteTournamentQualificationRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"TournamentQualification {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetTournamentQualificationRequest : IRequest<TournamentQualificationDto>
{
    public Guid Id { get; set; }
    public GetTournamentQualificationRequest(Guid id) => Id = id;
}

public class TournamentQualificationByIdSpec : Specification<TournamentQualificationEntity, TournamentQualificationDto>, ISingleResultSpecification
{
    public TournamentQualificationByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetTournamentQualificationRequestHandler : IRequestHandler<GetTournamentQualificationRequest, TournamentQualificationDto>
{
    private readonly IReadRepository<TournamentQualificationEntity> _repository;
    public GetTournamentQualificationRequestHandler(IReadRepository<TournamentQualificationEntity> repository) => _repository = repository;

    public async Task<TournamentQualificationDto> Handle(GetTournamentQualificationRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new TournamentQualificationByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"TournamentQualification {request.Id} not found.");
}

public class SearchTournamentQualificationsRequest : PaginationFilter, IRequest<PaginationResponse<TournamentQualificationDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? FromGroupId { get; set; }
    public Guid? ToRoundId { get; set; }
    public string? QualificationStatus { get; set; }
}

public class SearchTournamentQualificationsSpec : EntitiesByPaginationFilterSpec<TournamentQualificationEntity, TournamentQualificationDto>
{
    public SearchTournamentQualificationsSpec(SearchTournamentQualificationsRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.FromGroupId == request.FromGroupId, request.FromGroupId.HasValue)
            .Where(x => x.ToRoundId == request.ToRoundId, request.ToRoundId.HasValue)
            .Where(x => x.QualificationStatus == request.QualificationStatus, !string.IsNullOrWhiteSpace(request.QualificationStatus))
            .OrderBy(x => x.QualificationPosition);
    }
}

public class SearchTournamentQualificationsRequestHandler : IRequestHandler<SearchTournamentQualificationsRequest, PaginationResponse<TournamentQualificationDto>>
{
    private readonly IReadRepository<TournamentQualificationEntity> _repository;
    public SearchTournamentQualificationsRequestHandler(IReadRepository<TournamentQualificationEntity> repository) => _repository = repository;

    public Task<PaginationResponse<TournamentQualificationDto>> Handle(SearchTournamentQualificationsRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchTournamentQualificationsSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
