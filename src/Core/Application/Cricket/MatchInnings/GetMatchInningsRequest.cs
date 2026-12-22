
using MatchInningsEntity = FSH.WebApi.Domain.Cricket.MatchInnings.MatchInnings;

namespace FSH.WebApi.Application.Cricket.MatchInnings;

public class GetMatchInningsRequest : IRequest<MatchInningsDto>, ISingleResultSpecification
{
    public Guid Id { get; set; }

    public GetMatchInningsRequest(Guid id)
    {
        Id = id;
    }
}

public class GetMatchInningsRequestSpec : Specification<MatchInningsEntity, MatchInningsDto>
{
    public GetMatchInningsRequestSpec(Guid id)
    {
        Query
            .Where(x => x.Id == id && !x.Deleted);
    }
}

public class GetMatchInningsRequestHandler : IRequestHandler<GetMatchInningsRequest, MatchInningsDto>
{
    private readonly IRepository<MatchInningsEntity> _repository;

    public GetMatchInningsRequestHandler(IRepository<MatchInningsEntity> repository)
    {
        _repository = repository;
    }

    public async Task<MatchInningsDto> Handle(
        GetMatchInningsRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetMatchInningsRequestSpec(request.Id),
            cancellationToken);

        return entity ?? throw new NotFoundException($"MatchInnings {request.Id} Not Found.");
    }
}
