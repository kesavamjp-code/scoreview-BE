
using FSH.WebApi.Domain.Cricket.TournamentTeams;

namespace FSH.WebApi.Application.Cricket.TournamentTeams;

public class GetTournamentTeamRequest : IRequest<TournamentTeamDto>
{
    public Guid Id { get; set; }

    public GetTournamentTeamRequest(Guid id)
    {
        Id = id;
    }
}

public class TournamentTeamByIdSpec : Specification<TournamentTeam, TournamentTeamDto>, ISingleResultSpecification
{
    public TournamentTeamByIdSpec(Guid id)
    {
        Query
            .Where(t => t.Id == id && !t.Deleted)
            .Include(t => t.Team);
    }
}

public class GetTournamentTeamRequestHandler : IRequestHandler<GetTournamentTeamRequest, TournamentTeamDto>
{
    private readonly IRepository<TournamentTeam> _repository;
    private readonly IStringLocalizer<GetTournamentTeamRequestHandler> _localizer;

    public GetTournamentTeamRequestHandler(
        IRepository<TournamentTeam> repository,
        IStringLocalizer<GetTournamentTeamRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<TournamentTeamDto> Handle(
        GetTournamentTeamRequest request,
        CancellationToken cancellationToken)
    {
        var registration = await _repository.FirstOrDefaultAsync(
            new TournamentTeamByIdSpec(request.Id),
            cancellationToken);

        _ = registration ?? throw new NotFoundException(
            _localizer["Tournament team registration not found."]);

        return registration;
    }
}
