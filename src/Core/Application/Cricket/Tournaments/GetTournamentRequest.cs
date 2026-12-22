using FSH.WebApi.Domain.Cricket.Tournament;

namespace FSH.WebApi.Application.Cricket.Tournaments;

public class GetTournamentRequest : IRequest<TournamentDto>
{
    public Guid Id { get; set; }

    public GetTournamentRequest(Guid id) => Id = id;
}

public class TournamentByIdSpec
    : Specification<Tournament, TournamentDto>,
      ISingleResultSpecification
{
    public TournamentByIdSpec(Guid id)
    {
        Query
            .Where(t => t.Id == id && !t.Deleted);
    }
}

public class GetTournamentRequestHandler
    : IRequestHandler<GetTournamentRequest, TournamentDto>
{
    private readonly IRepository<Tournament> _repository;
    private readonly IStringLocalizer _t;

    public GetTournamentRequestHandler(
        IRepository<Tournament> repository,
        IStringLocalizer<GetTournamentRequestHandler> localizer)
    {
        _repository = repository;
        _t = localizer;
    }

    public async Task<TournamentDto> Handle(
        GetTournamentRequest request,
        CancellationToken cancellationToken)
    {
        return await _repository.FirstOrDefaultAsync(
            new TournamentByIdSpec(request.Id),
            cancellationToken)
            ?? throw new NotFoundException(
                _t["Tournament {0} Not Found.", request.Id]);
    }
}
