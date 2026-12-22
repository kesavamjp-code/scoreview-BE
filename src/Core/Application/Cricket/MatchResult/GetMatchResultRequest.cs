using MatchResultEntity = FSH.WebApi.Domain.Cricket.MatchResult.MatchResult;

namespace FSH.WebApi.Application.Cricket.MatchResult;

public class GetMatchResultRequest : IRequest<MatchResultDto>, ISingleResultSpecification
{
    public Guid Id { get; set; }

    public GetMatchResultRequest(Guid id)
    {
        Id = id;
    }
}

public class GetMatchResultRequestHandler : IRequestHandler<GetMatchResultRequest, MatchResultDto>
{
    private readonly IRepository<MatchResultEntity> _repository;

    public GetMatchResultRequestHandler(IRepository<MatchResultEntity> repository)
    {
        _repository = repository;
    }

    public async Task<MatchResultDto> Handle(GetMatchResultRequest request, CancellationToken cancellationToken)
    {
        var spec = new GetMatchResultSpecification(request.Id);

        return await _repository.FirstOrDefaultAsync(spec, cancellationToken)
            ?? throw new NotFoundException("Match Result not found.");
    }
}

public class GetMatchResultSpecification : Specification<MatchResultEntity, MatchResultDto>
{
    public GetMatchResultSpecification(Guid id)
    {
        Query
            .Where(x => x.Id == id && !x.Deleted);
    }
}