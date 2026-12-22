using MatchOfficialEntity = FSH.WebApi.Domain.Cricket.MatchOfficials.MatchOfficial;

namespace FSH.WebApi.Application.Cricket.MatchOfficials;

public class GetMatchOfficialRequest : IRequest<MatchOfficialDto>, ISingleResultSpecification
{
    public Guid Id { get; set; }

    public GetMatchOfficialRequest(Guid id)
    {
        Id = id;
    }
}

public class GetMatchOfficialRequestHandler : IRequestHandler<GetMatchOfficialRequest, MatchOfficialDto>
{
    private readonly IRepository<MatchOfficialEntity> _repository;

    public GetMatchOfficialRequestHandler(IRepository<MatchOfficialEntity> repository)
    {
        _repository = repository;
    }

    public async Task<MatchOfficialDto> Handle(GetMatchOfficialRequest request, CancellationToken cancellationToken)
    {
        var spec = new GetMatchOfficialSpecification(request.Id);

        return await _repository.FirstOrDefaultAsync(spec, cancellationToken)
            ?? throw new NotFoundException("Match Official not found.");
    }
}

public class GetMatchOfficialSpecification : Specification<MatchOfficialEntity, MatchOfficialDto>
{
    public GetMatchOfficialSpecification(Guid id)
    {
        Query.Where(x => x.Id == id && !x.Deleted);
    }
}