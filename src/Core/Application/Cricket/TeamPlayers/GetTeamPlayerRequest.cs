using FSH.WebApi.Domain.Cricket.TeamPlayers;

namespace FSH.WebApi.Application.Cricket.TeamPlayers;

public class GetTeamPlayerRequest : IRequest<TeamPlayerDto>
{
    public Guid Id { get; set; }

    public GetTeamPlayerRequest(Guid id)
    {
        Id = id;
    }
}

public class TeamPlayerByIdSpec
    : Specification<TeamPlayer, TeamPlayerDto>, ISingleResultSpecification
{
    public TeamPlayerByIdSpec(Guid id)
    {
        Query
            .Where(tp => tp.Id == id && !tp.Deleted)
            .Include(tp => tp.Team)
            .Include(tp => tp.Player);
    }
}

public class GetTeamPlayerRequestHandler
    : IRequestHandler<GetTeamPlayerRequest, TeamPlayerDto>
{
    private readonly IRepository<TeamPlayer> _repository;
    private readonly IStringLocalizer<GetTeamPlayerRequestHandler> _localizer;

    public GetTeamPlayerRequestHandler(
        IRepository<TeamPlayer> repository,
        IStringLocalizer<GetTeamPlayerRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<TeamPlayerDto> Handle(
        GetTeamPlayerRequest request,
        CancellationToken cancellationToken)
    {
        var teamPlayer = await _repository.FirstOrDefaultAsync(
            new TeamPlayerByIdSpec(request.Id),
            cancellationToken);

        _ = teamPlayer ?? throw new NotFoundException(
            _localizer["Team player registration not found."]);

        return teamPlayer;
    }
}