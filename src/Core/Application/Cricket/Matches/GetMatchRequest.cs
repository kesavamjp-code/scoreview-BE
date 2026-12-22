using FSH.WebApi.Domain.Cricket.Matches;

namespace FSH.WebApi.Application.Cricket.Matches;

public class GetMatchRequest : IRequest<MatchDto>
{
    public Guid Id { get; set; }

    public GetMatchRequest(Guid id)
    {
        Id = id;
    }
}

public class MatchByIdSpec
    : Specification<Match, MatchDto>, ISingleResultSpecification
{
    public MatchByIdSpec(Guid id)
    {
        Query.Where(m => m.Id == id && !m.Deleted);
    }
}

public class GetMatchRequestHandler
    : IRequestHandler<GetMatchRequest, MatchDto>
{
    private readonly IRepository<Match> _repository;
    private readonly IStringLocalizer<GetMatchRequestHandler> _localizer;

    public GetMatchRequestHandler(
        IRepository<Match> repository,
        IStringLocalizer<GetMatchRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<MatchDto> Handle(
        GetMatchRequest request,
        CancellationToken cancellationToken)
    {
        var match = await _repository.FirstOrDefaultAsync(
            new MatchByIdSpec(request.Id),
            cancellationToken);

        _ = match ?? throw new NotFoundException(
            _localizer["Match not found."]);

        return match;
    }
}