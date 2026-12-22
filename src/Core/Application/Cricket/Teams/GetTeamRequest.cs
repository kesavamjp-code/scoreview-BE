
using FSH.WebApi.Domain.Cricket.Teams;

namespace FSH.WebApi.Application.Cricket.Teams;

public class GetTeamRequest : IRequest<TeamDto>
{
    public Guid Id { get; set; }

    public GetTeamRequest(Guid id) => Id = id;
}

public class TeamByIdSpec
    : Specification<Team, TeamDto>,
      ISingleResultSpecification
{
    public TeamByIdSpec(Guid id)
    {
        Query.Where(t => t.Id == id && !t.Deleted);
    }
}

public class GetTeamRequestHandler
    : IRequestHandler<GetTeamRequest, TeamDto>
{
    private readonly IRepository<Team> _repository;
    private readonly IStringLocalizer _t;

    public GetTeamRequestHandler(
        IRepository<Team> repository,
        IStringLocalizer<GetTeamRequestHandler> localizer)
    {
        _repository = repository;
        _t = localizer;
    }

    public async Task<TeamDto> Handle(
        GetTeamRequest request,
        CancellationToken cancellationToken)
    {
        return await _repository.FirstOrDefaultAsync(
            new TeamByIdSpec(request.Id),
            cancellationToken)
            ?? throw new NotFoundException(
                _t["Team {0} Not Found.", request.Id]);
    }
}
