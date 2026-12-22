using FSH.WebApi.Domain.Cricket.Masters;
using MatchType = FSH.WebApi.Domain.Cricket.Masters.MatchType;
using MatchTypeMaster = FSH.WebApi.Domain.Cricket.Masters.MatchType;

namespace FSH.WebApi.Application.Cricket.Masters;

// ==================== SHARED LOOKUP DTOs ====================
public class CityDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Country { get; set; } = string.Empty;
    public string? Pincode { get; set; }
    public bool IsActive { get; set; }
}

public class MasterLookupDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Category { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class ExtraTypeDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DefaultRuns { get; set; }
    public bool IsLegalDelivery { get; set; }
    public bool CountsAgainstBowler { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class WicketTypeDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool CreditsBowler { get; set; }
    public bool RequiresFielder { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class AllCricketMastersDto : IDto
{
    public List<GroundDto> Grounds { get; set; } = new();
    public List<TournamentCategoryDto> TournamentCategories { get; set; } = new();
    public List<BallTypeDto> BallTypes { get; set; } = new();
    public List<PitchTypeDto> PitchTypes { get; set; } = new();
    public List<MatchTypeDto> MatchTypes { get; set; } = new();
    public List<CityDto> Cities { get; set; } = new();
    public List<MasterLookupDto> PlayerRoles { get; set; } = new();
    public List<MasterLookupDto> BattingStyles { get; set; } = new();
    public List<MasterLookupDto> BowlingStyles { get; set; } = new();
    public List<MasterLookupDto> OfficialRoles { get; set; } = new();
    public List<ExtraTypeDto> ExtraTypes { get; set; } = new();
    public List<WicketTypeDto> WicketTypes { get; set; } = new();
    public List<MasterLookupDto> ResultTypes { get; set; } = new();
    public List<MasterLookupDto> AwardTypes { get; set; } = new();
}

// ==================== ALL MASTERS BUNDLE ====================
public class GetAllCricketMastersRequest : IRequest<AllCricketMastersDto>
{
}

public class GetAllCricketMastersRequestHandler : IRequestHandler<GetAllCricketMastersRequest, AllCricketMastersDto>
{
    private readonly IReadRepository<Ground> _grounds;
    private readonly IReadRepository<TournamentCategory> _categories;
    private readonly IReadRepository<BallType> _ballTypes;
    private readonly IReadRepository<PitchType> _pitchTypes;
    private readonly IReadRepository<MatchTypeMaster> _matchTypes;
    private readonly IReadRepository<City> _cities;
    private readonly IReadRepository<PlayerRole> _playerRoles;
    private readonly IReadRepository<BattingStyle> _battingStyles;
    private readonly IReadRepository<BowlingStyle> _bowlingStyles;
    private readonly IReadRepository<OfficialRole> _officialRoles;
    private readonly IReadRepository<ExtraType> _extraTypes;
    private readonly IReadRepository<WicketType> _wicketTypes;
    private readonly IReadRepository<ResultType> _resultTypes;
    private readonly IReadRepository<AwardType> _awardTypes;

    public GetAllCricketMastersRequestHandler(
        IReadRepository<Ground> grounds,
        IReadRepository<TournamentCategory> categories,
        IReadRepository<BallType> ballTypes,
        IReadRepository<PitchType> pitchTypes,
        IReadRepository<MatchTypeMaster> matchTypes,
        IReadRepository<City> cities,
        IReadRepository<PlayerRole> playerRoles,
        IReadRepository<BattingStyle> battingStyles,
        IReadRepository<BowlingStyle> bowlingStyles,
        IReadRepository<OfficialRole> officialRoles,
        IReadRepository<ExtraType> extraTypes,
        IReadRepository<WicketType> wicketTypes,
        IReadRepository<ResultType> resultTypes,
        IReadRepository<AwardType> awardTypes)
    {
        _grounds = grounds;
        _categories = categories;
        _ballTypes = ballTypes;
        _pitchTypes = pitchTypes;
        _matchTypes = matchTypes;
        _cities = cities;
        _playerRoles = playerRoles;
        _battingStyles = battingStyles;
        _bowlingStyles = bowlingStyles;
        _officialRoles = officialRoles;
        _extraTypes = extraTypes;
        _wicketTypes = wicketTypes;
        _resultTypes = resultTypes;
        _awardTypes = awardTypes;
    }

    public async Task<AllCricketMastersDto> Handle(GetAllCricketMastersRequest request, CancellationToken cancellationToken)
    {
        var grounds = await _grounds.ListAsync(new ActiveGroundsSpec(), cancellationToken);
        var categories = await _categories.ListAsync(new ActiveTournamentCategoriesSpec(), cancellationToken);
        var ballTypes = await _ballTypes.ListAsync(new ActiveBallTypesSpec(), cancellationToken);
        var pitchTypes = await _pitchTypes.ListAsync(new ActivePitchTypesSpec(), cancellationToken);
        var matchTypes = await _matchTypes.ListAsync(new ActiveMatchTypesSpec(), cancellationToken);

        var cities = (await _cities.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.Name)
            .Select(x => new CityDto { Id = x.Id, Name = x.Name, State = x.State, Country = x.Country, Pincode = x.Pincode, IsActive = x.IsActive }).ToList();

        var playerRoles = (await _playerRoles.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        var battingStyles = (await _battingStyles.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        var bowlingStyles = (await _bowlingStyles.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Category = x.Category, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        var officialRoles = (await _officialRoles.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        var extraTypes = (await _extraTypes.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new ExtraTypeDto { Id = x.Id, Name = x.Name, Code = x.Code, DefaultRuns = x.DefaultRuns, IsLegalDelivery = x.IsLegalDelivery, CountsAgainstBowler = x.CountsAgainstBowler, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        var wicketTypes = (await _wicketTypes.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new WicketTypeDto { Id = x.Id, Name = x.Name, Code = x.Code, CreditsBowler = x.CreditsBowler, RequiresFielder = x.RequiresFielder, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        var resultTypes = (await _resultTypes.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        var awardTypes = (await _awardTypes.ListAsync(cancellationToken))
            .Where(x => !x.Deleted && x.IsActive).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();

        return new AllCricketMastersDto
        {
            Grounds = grounds,
            TournamentCategories = categories,
            BallTypes = ballTypes,
            PitchTypes = pitchTypes,
            MatchTypes = matchTypes,
            Cities = cities,
            PlayerRoles = playerRoles,
            BattingStyles = battingStyles,
            BowlingStyles = bowlingStyles,
            OfficialRoles = officialRoles,
            ExtraTypes = extraTypes,
            WicketTypes = wicketTypes,
            ResultTypes = resultTypes,
            AwardTypes = awardTypes
        };
    }
}

// ==================== CITY CRUD ====================
public class CreateCityRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Country { get; set; } = "India";
    public string? Pincode { get; set; }
}

public class UpdateCityRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? State { get; set; }
    public string Country { get; set; } = "India";
    public string? Pincode { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DeleteCityRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteCityRequest(Guid id) => Id = id;
}

public class GetCitiesRequest : IRequest<List<CityDto>>
{
}

public class CityHandlers :
    IRequestHandler<CreateCityRequest, Guid>,
    IRequestHandler<UpdateCityRequest, Guid>,
    IRequestHandler<DeleteCityRequest, Guid>,
    IRequestHandler<GetCitiesRequest, List<CityDto>>
{
    private readonly IRepositoryWithEvents<City> _repo;
    public CityHandlers(IRepositoryWithEvents<City> repo) => _repo = repo;

    public async Task<Guid> Handle(CreateCityRequest request, CancellationToken cancellationToken)
    {
        var e = new City(request.Name, request.State, request.Country, request.Pincode);
        await _repo.AddAsync(e, cancellationToken);
        return e.Id;
    }

    public async Task<Guid> Handle(UpdateCityRequest request, CancellationToken cancellationToken)
    {
        var e = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"City {request.Id} not found.");
        e.Update(request.Name, request.State, request.Country, request.Pincode, request.IsActive);
        await _repo.UpdateAsync(e, cancellationToken);
        return e.Id;
    }

    public async Task<Guid> Handle(DeleteCityRequest request, CancellationToken cancellationToken)
    {
        var e = await _repo.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException($"City {request.Id} not found.");
        e.Deleted = true;
        e.DeletedOn = DateTime.UtcNow;
        await _repo.UpdateAsync(e, cancellationToken);
        return e.Id;
    }

    public async Task<List<CityDto>> Handle(GetCitiesRequest request, CancellationToken cancellationToken) =>
        (await _repo.ListAsync(cancellationToken))
            .Where(x => !x.Deleted)
            .OrderBy(x => x.Name)
            .Select(x => new CityDto { Id = x.Id, Name = x.Name, State = x.State, Country = x.Country, Pincode = x.Pincode, IsActive = x.IsActive })
            .ToList();
}

// ==================== GENERIC LOOKUP MASTER CREATE/UPDATE/DELETE ====================
public class CreateMasterLookupRequest : IRequest<Guid>
{
    public string MasterType { get; set; } = string.Empty; // player-roles, batting-styles, bowling-styles, official-roles, result-types, award-types
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Category { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public class UpdateMasterLookupRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string MasterType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Category { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DeleteMasterLookupRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string MasterType { get; set; } = string.Empty;
    public DeleteMasterLookupRequest(string masterType, Guid id)
    {
        MasterType = masterType;
        Id = id;
    }
}

public class GetMasterLookupListRequest : IRequest<List<MasterLookupDto>>
{
    public string MasterType { get; set; } = string.Empty;
    public GetMasterLookupListRequest(string masterType) => MasterType = masterType;
}

public class LookupMasterHandlers :
    IRequestHandler<CreateMasterLookupRequest, Guid>,
    IRequestHandler<UpdateMasterLookupRequest, Guid>,
    IRequestHandler<DeleteMasterLookupRequest, Guid>,
    IRequestHandler<GetMasterLookupListRequest, List<MasterLookupDto>>
{
    private readonly IRepositoryWithEvents<PlayerRole> _playerRoles;
    private readonly IRepositoryWithEvents<BattingStyle> _battingStyles;
    private readonly IRepositoryWithEvents<BowlingStyle> _bowlingStyles;
    private readonly IRepositoryWithEvents<OfficialRole> _officialRoles;
    private readonly IRepositoryWithEvents<ResultType> _resultTypes;
    private readonly IRepositoryWithEvents<AwardType> _awardTypes;

    public LookupMasterHandlers(
        IRepositoryWithEvents<PlayerRole> playerRoles,
        IRepositoryWithEvents<BattingStyle> battingStyles,
        IRepositoryWithEvents<BowlingStyle> bowlingStyles,
        IRepositoryWithEvents<OfficialRole> officialRoles,
        IRepositoryWithEvents<ResultType> resultTypes,
        IRepositoryWithEvents<AwardType> awardTypes)
    {
        _playerRoles = playerRoles;
        _battingStyles = battingStyles;
        _bowlingStyles = bowlingStyles;
        _officialRoles = officialRoles;
        _resultTypes = resultTypes;
        _awardTypes = awardTypes;
    }

    public async Task<Guid> Handle(CreateMasterLookupRequest r, CancellationToken ct)
    {
        switch (r.MasterType.Trim().ToLowerInvariant())
        {
            case "player-roles":
                var pr = new PlayerRole(r.Name, r.Code, r.Description, r.DisplayOrder);
                await _playerRoles.AddAsync(pr, ct);
                return pr.Id;
            case "batting-styles":
                var bs = new BattingStyle(r.Name, r.Code, r.Description, r.DisplayOrder);
                await _battingStyles.AddAsync(bs, ct);
                return bs.Id;
            case "bowling-styles":
                var bw = new BowlingStyle(r.Name, r.Code, r.Category, r.Description, r.DisplayOrder);
                await _bowlingStyles.AddAsync(bw, ct);
                return bw.Id;
            case "official-roles":
                var or = new OfficialRole(r.Name, r.Code, r.Description, r.DisplayOrder);
                await _officialRoles.AddAsync(or, ct);
                return or.Id;
            case "result-types":
                var rt = new ResultType(r.Name, r.Code ?? r.Name.ToUpperInvariant(), r.Description, r.DisplayOrder);
                await _resultTypes.AddAsync(rt, ct);
                return rt.Id;
            case "award-types":
                var at = new AwardType(r.Name, r.Code ?? r.Name.ToUpperInvariant(), r.Description, r.DisplayOrder);
                await _awardTypes.AddAsync(at, ct);
                return at.Id;
            default:
                throw new NotFoundException($"Unknown master type '{r.MasterType}'.");
        }
    }

    public async Task<Guid> Handle(UpdateMasterLookupRequest r, CancellationToken ct)
    {
        switch (r.MasterType.Trim().ToLowerInvariant())
        {
            case "player-roles":
                var pr = await _playerRoles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"PlayerRole {r.Id} not found.");
                pr.Update(r.Name, r.Code, r.Description, r.DisplayOrder, r.IsActive);
                await _playerRoles.UpdateAsync(pr, ct);
                return pr.Id;
            case "batting-styles":
                var bs = await _battingStyles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"BattingStyle {r.Id} not found.");
                bs.Update(r.Name, r.Code, r.Description, r.DisplayOrder, r.IsActive);
                await _battingStyles.UpdateAsync(bs, ct);
                return bs.Id;
            case "bowling-styles":
                var bw = await _bowlingStyles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"BowlingStyle {r.Id} not found.");
                bw.Update(r.Name, r.Code, r.Category, r.Description, r.DisplayOrder, r.IsActive);
                await _bowlingStyles.UpdateAsync(bw, ct);
                return bw.Id;
            case "official-roles":
                var or = await _officialRoles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"OfficialRole {r.Id} not found.");
                or.Update(r.Name, r.Code, r.Description, r.DisplayOrder, r.IsActive);
                await _officialRoles.UpdateAsync(or, ct);
                return or.Id;
            case "result-types":
                var rt = await _resultTypes.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"ResultType {r.Id} not found.");
                rt.Update(r.Name, r.Code ?? rt.Code, r.Description, r.DisplayOrder, r.IsActive);
                await _resultTypes.UpdateAsync(rt, ct);
                return rt.Id;
            case "award-types":
                var at = await _awardTypes.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"AwardType {r.Id} not found.");
                at.Update(r.Name, r.Code ?? at.Code, r.Description, r.DisplayOrder, r.IsActive);
                await _awardTypes.UpdateAsync(at, ct);
                return at.Id;
            default:
                throw new NotFoundException($"Unknown master type '{r.MasterType}'.");
        }
    }

    public async Task<Guid> Handle(DeleteMasterLookupRequest r, CancellationToken ct)
    {
        switch (r.MasterType.Trim().ToLowerInvariant())
        {
            case "player-roles":
                var pr = await _playerRoles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"PlayerRole {r.Id} not found.");
                pr.Deleted = true; pr.DeletedOn = DateTime.UtcNow; await _playerRoles.UpdateAsync(pr, ct); return pr.Id;
            case "batting-styles":
                var bs = await _battingStyles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"BattingStyle {r.Id} not found.");
                bs.Deleted = true; bs.DeletedOn = DateTime.UtcNow; await _battingStyles.UpdateAsync(bs, ct); return bs.Id;
            case "bowling-styles":
                var bw = await _bowlingStyles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"BowlingStyle {r.Id} not found.");
                bw.Deleted = true; bw.DeletedOn = DateTime.UtcNow; await _bowlingStyles.UpdateAsync(bw, ct); return bw.Id;
            case "official-roles":
                var or = await _officialRoles.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"OfficialRole {r.Id} not found.");
                or.Deleted = true; or.DeletedOn = DateTime.UtcNow; await _officialRoles.UpdateAsync(or, ct); return or.Id;
            case "result-types":
                var rt = await _resultTypes.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"ResultType {r.Id} not found.");
                rt.Deleted = true; rt.DeletedOn = DateTime.UtcNow; await _resultTypes.UpdateAsync(rt, ct); return rt.Id;
            case "award-types":
                var at = await _awardTypes.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"AwardType {r.Id} not found.");
                at.Deleted = true; at.DeletedOn = DateTime.UtcNow; await _awardTypes.UpdateAsync(at, ct); return at.Id;
            default:
                throw new NotFoundException($"Unknown master type '{r.MasterType}'.");
        }
    }

    public async Task<List<MasterLookupDto>> Handle(GetMasterLookupListRequest r, CancellationToken ct) =>
        r.MasterType.Trim().ToLowerInvariant() switch
        {
            "player-roles" => (await _playerRoles.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
                .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList(),
            "batting-styles" => (await _battingStyles.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
                .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList(),
            "bowling-styles" => (await _bowlingStyles.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
                .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Category = x.Category, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList(),
            "official-roles" => (await _officialRoles.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
                .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList(),
            "result-types" => (await _resultTypes.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
                .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList(),
            "award-types" => (await _awardTypes.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
                .Select(x => new MasterLookupDto { Id = x.Id, Name = x.Name, Code = x.Code, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList(),
            _ => throw new NotFoundException($"Unknown master type '{r.MasterType}'.")
        };
}

// ==================== EXTRA TYPE CRUD ====================
public class CreateExtraTypeRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DefaultRuns { get; set; } = 1;
    public bool IsLegalDelivery { get; set; }
    public bool CountsAgainstBowler { get; set; } = true;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public class UpdateExtraTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DefaultRuns { get; set; } = 1;
    public bool IsLegalDelivery { get; set; }
    public bool CountsAgainstBowler { get; set; } = true;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DeleteExtraTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteExtraTypeRequest(Guid id) => Id = id;
}

public class GetExtraTypesRequest : IRequest<List<ExtraTypeDto>>
{
}

public class ExtraTypeHandlers :
    IRequestHandler<CreateExtraTypeRequest, Guid>,
    IRequestHandler<UpdateExtraTypeRequest, Guid>,
    IRequestHandler<DeleteExtraTypeRequest, Guid>,
    IRequestHandler<GetExtraTypesRequest, List<ExtraTypeDto>>
{
    private readonly IRepositoryWithEvents<ExtraType> _repo;
    public ExtraTypeHandlers(IRepositoryWithEvents<ExtraType> repo) => _repo = repo;

    public async Task<Guid> Handle(CreateExtraTypeRequest r, CancellationToken ct)
    {
        var e = new ExtraType(r.Name, r.Code, r.DefaultRuns, r.IsLegalDelivery, r.CountsAgainstBowler, r.Description, r.DisplayOrder);
        await _repo.AddAsync(e, ct);
        return e.Id;
    }

    public async Task<Guid> Handle(UpdateExtraTypeRequest r, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"ExtraType {r.Id} not found.");
        e.Update(r.Name, r.Code, r.DefaultRuns, r.IsLegalDelivery, r.CountsAgainstBowler, r.Description, r.DisplayOrder, r.IsActive);
        await _repo.UpdateAsync(e, ct);
        return e.Id;
    }

    public async Task<Guid> Handle(DeleteExtraTypeRequest r, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"ExtraType {r.Id} not found.");
        e.Deleted = true; e.DeletedOn = DateTime.UtcNow; await _repo.UpdateAsync(e, ct); return e.Id;
    }

    public async Task<List<ExtraTypeDto>> Handle(GetExtraTypesRequest r, CancellationToken ct) =>
        (await _repo.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new ExtraTypeDto { Id = x.Id, Name = x.Name, Code = x.Code, DefaultRuns = x.DefaultRuns, IsLegalDelivery = x.IsLegalDelivery, CountsAgainstBowler = x.CountsAgainstBowler, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();
}

// ==================== WICKET TYPE CRUD ====================
public class CreateWicketTypeRequest : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool CreditsBowler { get; set; } = true;
    public bool RequiresFielder { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

public class UpdateWicketTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool CreditsBowler { get; set; } = true;
    public bool RequiresFielder { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class DeleteWicketTypeRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public DeleteWicketTypeRequest(Guid id) => Id = id;
}

public class GetWicketTypesRequest : IRequest<List<WicketTypeDto>>
{
}

public class WicketTypeHandlers :
    IRequestHandler<CreateWicketTypeRequest, Guid>,
    IRequestHandler<UpdateWicketTypeRequest, Guid>,
    IRequestHandler<DeleteWicketTypeRequest, Guid>,
    IRequestHandler<GetWicketTypesRequest, List<WicketTypeDto>>
{
    private readonly IRepositoryWithEvents<WicketType> _repo;
    public WicketTypeHandlers(IRepositoryWithEvents<WicketType> repo) => _repo = repo;

    public async Task<Guid> Handle(CreateWicketTypeRequest r, CancellationToken ct)
    {
        var e = new WicketType(r.Name, r.Code, r.CreditsBowler, r.RequiresFielder, r.Description, r.DisplayOrder);
        await _repo.AddAsync(e, ct);
        return e.Id;
    }

    public async Task<Guid> Handle(UpdateWicketTypeRequest r, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"WicketType {r.Id} not found.");
        e.Update(r.Name, r.Code, r.CreditsBowler, r.RequiresFielder, r.Description, r.DisplayOrder, r.IsActive);
        await _repo.UpdateAsync(e, ct);
        return e.Id;
    }

    public async Task<Guid> Handle(DeleteWicketTypeRequest r, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(r.Id, ct) ?? throw new NotFoundException($"WicketType {r.Id} not found.");
        e.Deleted = true; e.DeletedOn = DateTime.UtcNow; await _repo.UpdateAsync(e, ct); return e.Id;
    }

    public async Task<List<WicketTypeDto>> Handle(GetWicketTypesRequest r, CancellationToken ct) =>
        (await _repo.ListAsync(ct)).Where(x => !x.Deleted).OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
            .Select(x => new WicketTypeDto { Id = x.Id, Name = x.Name, Code = x.Code, CreditsBowler = x.CreditsBowler, RequiresFielder = x.RequiresFielder, Description = x.Description, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive }).ToList();
}
