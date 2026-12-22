
using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;

namespace FSH.WebApi.Application.Cricket.MatchPlayingXI;

public class GetMatchPlayingXIRequest : IRequest<MatchPlayingXIDto>
{
    public Guid Id { get; set; }

    public GetMatchPlayingXIRequest(Guid id)
    {
        Id = id;
    }
}

public class MatchPlayingXIByIdSpec
    : Specification<MatchPlayingXIEntity, MatchPlayingXIDto>,
        ISingleResultSpecification
{
    public MatchPlayingXIByIdSpec(Guid id)
    {
        Query.Where(x => x.Id == id && !x.Deleted);
    }
}

public class GetMatchPlayingXIRequestHandler
    : IRequestHandler<GetMatchPlayingXIRequest, MatchPlayingXIDto>
{
    private readonly IRepository<MatchPlayingXIEntity> _repository;

    public GetMatchPlayingXIRequestHandler(
        IRepository<MatchPlayingXIEntity> repository)
    {
        _repository = repository;
    }

    public async Task<MatchPlayingXIDto> Handle(
        GetMatchPlayingXIRequest request,
        CancellationToken cancellationToken)
    {
        var spec = new MatchPlayingXIByIdSpec(request.Id);

        var result = await _repository.FirstOrDefaultAsync(
            spec,
            cancellationToken);

        return result ?? throw new NotFoundException(
            $"Match Playing XI {request.Id} Not Found.");
    }
}
