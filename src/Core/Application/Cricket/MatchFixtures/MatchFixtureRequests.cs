using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.MatchFixtures;
using FSH.WebApi.Domain.Cricket.MatchSchedules;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.TournamentGroups;
using FSH.WebApi.Domain.Cricket.TournamentGroupTeams;
using FSH.WebApi.Domain.Cricket.TournamentTeams;
using Mapster;

namespace FSH.WebApi.Application.Cricket.MatchFixtures;

public class MatchFixtureDto : IDto
{
    public Guid Id { get; set; }
    public Guid TournamentId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? MatchId { get; set; }
    public int FixtureNumber { get; set; }
    public string FixtureLabel { get; set; } = string.Empty;
    public Guid? HomeTeamId { get; set; }
    public Guid? AwayTeamId { get; set; }
    public Guid? WinnerTeamId { get; set; }
    public string? PlaceholderHome { get; set; }
    public string? PlaceholderAway { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public Guid? GroundId { get; set; }
    public int TotalOvers { get; set; }
    public Guid? NextFixtureId { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateMatchFixtureRequest : IRequest<Guid>
{
    public Guid TournamentId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? MatchId { get; set; }
    public int FixtureNumber { get; set; }
    public string FixtureLabel { get; set; } = string.Empty;
    public Guid? HomeTeamId { get; set; }
    public Guid? AwayTeamId { get; set; }
    public string? PlaceholderHome { get; set; }
    public string? PlaceholderAway { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public Guid? GroundId { get; set; }
    public int TotalOvers { get; set; } = 20;
    public Guid? NextFixtureId { get; set; }
    public string Status { get; set; } = "Generated";
}

public class CreateMatchFixtureRequestValidator : CustomValidator<CreateMatchFixtureRequest>
{
    public CreateMatchFixtureRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.FixtureLabel).NotEmpty().MaximumLength(200);
    }
}

public class CreateMatchFixtureRequestHandler : IRequestHandler<CreateMatchFixtureRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchFixture> _repository;
    public CreateMatchFixtureRequestHandler(IRepositoryWithEvents<MatchFixture> repository) => _repository = repository;

    public async Task<Guid> Handle(CreateMatchFixtureRequest request, CancellationToken cancellationToken)
    {
        var entity = new MatchFixture(
            request.TournamentId,
            request.TournamentRoundId,
            request.TournamentGroupId,
            request.MatchId,
            request.FixtureNumber,
            request.FixtureLabel,
            request.HomeTeamId,
            request.AwayTeamId,
            request.PlaceholderHome,
            request.PlaceholderAway,
            request.ScheduledDate,
            request.StartTime,
            request.GroundId,
            request.TotalOvers,
            request.NextFixtureId,
            request.Status);

        await _repository.AddAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GenerateGroupFixturesRequest : IRequest<List<MatchFixtureDto>>
{
    public Guid TournamentId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid GroundId { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;
    public TimeSpan DefaultStartTime { get; set; } = new(9, 0, 0);
    public int TotalOvers { get; set; } = 20;
    public int MatchesPerDay { get; set; } = 2;
    public bool DoubleRoundRobin { get; set; }
    public bool CreateMatches { get; set; } = true;
}

public class GenerateGroupFixturesRequestValidator : CustomValidator<GenerateGroupFixturesRequest>
{
    public GenerateGroupFixturesRequestValidator()
    {
        RuleFor(x => x.TournamentId).NotEmpty();
        RuleFor(x => x.GroundId).NotEmpty();
        RuleFor(x => x.TotalOvers).GreaterThan(0);
    }
}

public class GenerateGroupFixturesRequestHandler : IRequestHandler<GenerateGroupFixturesRequest, List<MatchFixtureDto>>
{
    private readonly IRepositoryWithEvents<MatchFixture> _fixtureRepository;
    private readonly IRepositoryWithEvents<Match> _matchRepository;
    private readonly IRepositoryWithEvents<MatchSchedule> _scheduleRepository;
    private readonly IReadRepository<TournamentGroup> _groupRepository;
    private readonly IReadRepository<TournamentGroupTeam> _groupTeamRepository;
    private readonly IReadRepository<TournamentTeam> _tournamentTeamRepository;
    private readonly IReadRepository<Team> _teamRepository;

    public GenerateGroupFixturesRequestHandler(
        IRepositoryWithEvents<MatchFixture> fixtureRepository,
        IRepositoryWithEvents<Match> matchRepository,
        IRepositoryWithEvents<MatchSchedule> scheduleRepository,
        IReadRepository<TournamentGroup> groupRepository,
        IReadRepository<TournamentGroupTeam> groupTeamRepository,
        IReadRepository<TournamentTeam> tournamentTeamRepository,
        IReadRepository<Team> teamRepository)
    {
        _fixtureRepository = fixtureRepository;
        _matchRepository = matchRepository;
        _scheduleRepository = scheduleRepository;
        _groupRepository = groupRepository;
        _groupTeamRepository = groupTeamRepository;
        _tournamentTeamRepository = tournamentTeamRepository;
        _teamRepository = teamRepository;
    }

    public async Task<List<MatchFixtureDto>> Handle(GenerateGroupFixturesRequest request, CancellationToken cancellationToken)
    {
        var allTeams = (await _teamRepository.ListAsync(cancellationToken))
            .Where(t => !t.Deleted)
            .ToDictionary(t => t.Id, t => t.Name);

        var existingMatches = (await _matchRepository.ListAsync(cancellationToken))
            .Where(m => m.TournamentId == request.TournamentId && !m.Deleted)
            .ToList();
        int nextMatchNumber = existingMatches.Count > 0 ? existingMatches.Max(m => m.MatchNumber) + 1 : 1;

        var existingFixtures = (await _fixtureRepository.ListAsync(cancellationToken))
            .Where(f => f.TournamentId == request.TournamentId && !f.Deleted)
            .ToList();
        int nextFixtureNumber = existingFixtures.Count > 0 ? existingFixtures.Max(f => f.FixtureNumber) + 1 : 1;

        var createdFixtures = new List<MatchFixture>();
        int matchesPerDay = Math.Max(1, request.MatchesPerDay);
        int scheduledIndex = 0;

        var groupsToProcess = new List<(Guid? GroupId, string GroupLabel, List<Guid> TeamIds)>();

        if (request.TournamentGroupId.HasValue)
        {
            var group = await _groupRepository.GetByIdAsync(request.TournamentGroupId.Value, cancellationToken)
                ?? throw new NotFoundException($"TournamentGroup {request.TournamentGroupId} not found.");
            var groupTeams = (await _groupTeamRepository.ListAsync(cancellationToken))
                .Where(gt => !gt.Deleted && gt.TournamentGroupId == group.Id)
                .OrderBy(gt => gt.SeedNumber)
                .Select(gt => gt.TeamId)
                .Distinct()
                .ToList();
            groupsToProcess.Add((group.Id, group.GroupName, groupTeams));
        }
        else
        {
            var groups = (await _groupRepository.ListAsync(cancellationToken))
                .Where(g => !g.Deleted && g.TournamentId == request.TournamentId)
                .Where(g => !request.TournamentRoundId.HasValue || g.TournamentRoundId == request.TournamentRoundId)
                .OrderBy(g => g.DisplayOrder)
                .ToList();

            if (groups.Count > 0)
            {
                var allGroupTeams = (await _groupTeamRepository.ListAsync(cancellationToken))
                    .Where(gt => !gt.Deleted && gt.TournamentId == request.TournamentId)
                    .ToList();

                foreach (var group in groups)
                {
                    var teamIds = allGroupTeams
                        .Where(gt => gt.TournamentGroupId == group.Id)
                        .OrderBy(gt => gt.SeedNumber)
                        .Select(gt => gt.TeamId)
                        .Distinct()
                        .ToList();
                    if (teamIds.Count >= 2)
                    {
                        groupsToProcess.Add((group.Id, group.GroupName, teamIds));
                    }
                }
            }
            else
            {
                var teamIds = (await _tournamentTeamRepository.ListAsync(cancellationToken))
                    .Where(tt => !tt.Deleted && tt.TournamentId == request.TournamentId)
                    .Select(tt => tt.TeamId)
                    .Distinct()
                    .ToList();
                groupsToProcess.Add((null, "League", teamIds));
            }
        }

        foreach (var (groupId, groupLabel, teamIds) in groupsToProcess)
        {
            var pairings = GenerateRoundRobinPairings(teamIds, request.DoubleRoundRobin);

            foreach (var (homeTeamId, awayTeamId) in pairings)
            {
                int dayOffset = scheduledIndex / matchesPerDay;
                int slotInDay = scheduledIndex % matchesPerDay;
                var matchDate = request.StartDate.Date.AddDays(dayOffset);
                var startTime = request.DefaultStartTime.Add(TimeSpan.FromHours(slotInDay * 4));
                if (startTime.TotalHours >= 24)
                {
                    startTime = TimeSpan.FromHours(startTime.TotalHours % 24);
                }

                string homeName = allTeams.TryGetValue(homeTeamId, out var hn) ? hn : "TBD";
                string awayName = allTeams.TryGetValue(awayTeamId, out var an) ? an : "TBD";
                string label = $"{groupLabel} - Match {nextFixtureNumber}: {homeName} vs {awayName}";

                Guid? matchId = null;
                if (request.CreateMatches)
                {
                    var match = new Match(
                        request.TournamentId,
                        request.GroundId,
                        homeTeamId,
                        awayTeamId,
                        label,
                        nextMatchNumber,
                        matchDate,
                        startTime,
                        request.TotalOvers,
                        groupId,
                        request.TournamentRoundId);
                    await _matchRepository.AddAsync(match, cancellationToken);
                    matchId = match.Id;

                    var schedule = new MatchSchedule(
                        request.TournamentId,
                        matchId,
                        groupId,
                        request.TournamentRoundId,
                        homeTeamId,
                        awayTeamId,
                        request.GroundId,
                        matchDate,
                        startTime,
                        startTime.Add(TimeSpan.FromHours(4)),
                        slotInDay == 0 ? "Morning" : $"Slot {slotInDay + 1}",
                        null,
                        "Scheduled");
                    await _scheduleRepository.AddAsync(schedule, cancellationToken);
                    nextMatchNumber++;
                }

                var fixture = new MatchFixture(
                    request.TournamentId,
                    request.TournamentRoundId,
                    groupId,
                    matchId,
                    nextFixtureNumber,
                    label,
                    homeTeamId,
                    awayTeamId,
                    homeName,
                    awayName,
                    matchDate,
                    startTime,
                    request.GroundId,
                    request.TotalOvers,
                    null,
                    matchId.HasValue ? "Scheduled" : "Generated");

                await _fixtureRepository.AddAsync(fixture, cancellationToken);
                createdFixtures.Add(fixture);

                nextFixtureNumber++;
                scheduledIndex++;
            }
        }

        return createdFixtures.Adapt<List<MatchFixtureDto>>();
    }

    private static List<(Guid Home, Guid Away)> GenerateRoundRobinPairings(List<Guid> teamIds, bool doubleRoundRobin)
    {
        var pairs = new List<(Guid, Guid)>();
        if (teamIds.Count < 2)
        {
            return pairs;
        }

        var working = new List<Guid?>(teamIds.Select(x => (Guid?)x));
        if (working.Count % 2 != 0)
        {
            working.Add(null); // bye
        }

        int numTeams = working.Count;
        int numRounds = numTeams - 1;
        int halfSize = numTeams / 2;

        for (int round = 0; round < numRounds; round++)
        {
            for (int i = 0; i < halfSize; i++)
            {
                var t1 = working[i];
                var t2 = working[numTeams - 1 - i];
                if (t1.HasValue && t2.HasValue)
                {
                    pairs.Add(round % 2 == 0 ? (t1.Value, t2.Value) : (t2.Value, t1.Value));
                }
            }

            // Circle-method rotation keeping index 0 fixed
            var last = working[numTeams - 1];
            working.RemoveAt(numTeams - 1);
            working.Insert(1, last);
        }

        if (doubleRoundRobin)
        {
            int firstLegCount = pairs.Count;
            for (int i = 0; i < firstLegCount; i++)
            {
                pairs.Add((pairs[i].Item2, pairs[i].Item1));
            }
        }

        return pairs;
    }
}

public class UpdateMatchFixtureRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public Guid? MatchId { get; set; }
    public int FixtureNumber { get; set; }
    public string FixtureLabel { get; set; } = string.Empty;
    public Guid? HomeTeamId { get; set; }
    public Guid? AwayTeamId { get; set; }
    public Guid? WinnerTeamId { get; set; }
    public string? PlaceholderHome { get; set; }
    public string? PlaceholderAway { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public TimeSpan? StartTime { get; set; }
    public Guid? GroundId { get; set; }
    public int TotalOvers { get; set; } = 20;
    public Guid? NextFixtureId { get; set; }
    public string Status { get; set; } = "Generated";
}

public class UpdateMatchFixtureRequestHandler : IRequestHandler<UpdateMatchFixtureRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchFixture> _repository;
    public UpdateMatchFixtureRequestHandler(IRepositoryWithEvents<MatchFixture> repository) => _repository = repository;

    public async Task<Guid> Handle(UpdateMatchFixtureRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchFixture {request.Id} not found.");

        entity.Update(
            request.TournamentRoundId,
            request.TournamentGroupId,
            request.MatchId,
            request.FixtureNumber,
            request.FixtureLabel,
            request.HomeTeamId,
            request.AwayTeamId,
            request.WinnerTeamId,
            request.PlaceholderHome,
            request.PlaceholderAway,
            request.ScheduledDate,
            request.StartTime,
            request.GroundId,
            request.TotalOvers,
            request.NextFixtureId,
            request.Status);

        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class DeleteMatchFixtureRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteMatchFixtureRequest(Guid id) => Id = id;
}

public class DeleteMatchFixtureRequestHandler : IRequestHandler<DeleteMatchFixtureRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchFixture> _repository;
    public DeleteMatchFixtureRequestHandler(IRepositoryWithEvents<MatchFixture> repository) => _repository = repository;

    public async Task<Guid> Handle(DeleteMatchFixtureRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        _ = entity ?? throw new NotFoundException($"MatchFixture {request.Id} not found.");
        entity.Deleted = true;
        entity.DeletedOn = DateTime.UtcNow;
        await _repository.UpdateAsync(entity, cancellationToken);
        return entity.Id;
    }
}

public class GetMatchFixtureRequest : IRequest<MatchFixtureDto>
{
    public Guid Id { get; set; }
    public GetMatchFixtureRequest(Guid id) => Id = id;
}

public class MatchFixtureByIdSpec : Specification<MatchFixture, MatchFixtureDto>, ISingleResultSpecification
{
    public MatchFixtureByIdSpec(Guid id) => Query.Where(x => x.Id == id && !x.Deleted);
}

public class GetMatchFixtureRequestHandler : IRequestHandler<GetMatchFixtureRequest, MatchFixtureDto>
{
    private readonly IReadRepository<MatchFixture> _repository;
    public GetMatchFixtureRequestHandler(IReadRepository<MatchFixture> repository) => _repository = repository;

    public async Task<MatchFixtureDto> Handle(GetMatchFixtureRequest request, CancellationToken cancellationToken) =>
        await _repository.FirstOrDefaultAsync(new MatchFixtureByIdSpec(request.Id), cancellationToken)
        ?? throw new NotFoundException($"MatchFixture {request.Id} not found.");
}

public class SearchMatchFixturesRequest : PaginationFilter, IRequest<PaginationResponse<MatchFixtureDto>>
{
    public Guid? TournamentId { get; set; }
    public Guid? TournamentRoundId { get; set; }
    public Guid? TournamentGroupId { get; set; }
    public string? Status { get; set; }
    public bool? IsActive { get; set; }
}

public class SearchMatchFixturesSpec : EntitiesByPaginationFilterSpec<MatchFixture, MatchFixtureDto>
{
    public SearchMatchFixturesSpec(SearchMatchFixturesRequest request)
        : base(request)
    {
        Query
            .Where(x => !x.Deleted)
            .Where(x => x.TournamentId == request.TournamentId, request.TournamentId.HasValue)
            .Where(x => x.TournamentRoundId == request.TournamentRoundId, request.TournamentRoundId.HasValue)
            .Where(x => x.TournamentGroupId == request.TournamentGroupId, request.TournamentGroupId.HasValue)
            .Where(x => x.Status == request.Status, !string.IsNullOrWhiteSpace(request.Status))
            .Where(x => x.IsActive == request.IsActive, request.IsActive.HasValue)
            .OrderBy(x => x.FixtureNumber);
    }
}

public class SearchMatchFixturesRequestHandler : IRequestHandler<SearchMatchFixturesRequest, PaginationResponse<MatchFixtureDto>>
{
    private readonly IReadRepository<MatchFixture> _repository;
    public SearchMatchFixturesRequestHandler(IReadRepository<MatchFixture> repository) => _repository = repository;

    public Task<PaginationResponse<MatchFixtureDto>> Handle(SearchMatchFixturesRequest request, CancellationToken cancellationToken) =>
        _repository.PaginatedListAsync(new SearchMatchFixturesSpec(request), request.PageNumber, request.PageSize, cancellationToken);
}
