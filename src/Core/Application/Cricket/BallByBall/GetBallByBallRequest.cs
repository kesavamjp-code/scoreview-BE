
using BallByBallEntity = FSH.WebApi.Domain.Cricket.BallByBall.BallByBall;

namespace FSH.WebApi.Application.Cricket.BallByBall;

public class GetBallByBallRequest : IRequest<BallByBallDto>, ISingleResultSpecification
{
    public Guid Id { get; set; }

    public GetBallByBallRequest(Guid id)
    {
        Id = id;
    }
}

public class GetBallByBallRequestSpec : Specification<BallByBallEntity, BallByBallDto>
{
    public GetBallByBallRequestSpec(Guid id)
    {
        Query
            .Where(x => x.Id == id && !x.Deleted);
    }
}

public class GetBallByBallRequestHandler : IRequestHandler<GetBallByBallRequest, BallByBallDto>
{
    private readonly IRepository<BallByBallEntity> _repository;

    public GetBallByBallRequestHandler(IRepository<BallByBallEntity> repository)
    {
        _repository = repository;
    }

    public async Task<BallByBallDto> Handle(
        GetBallByBallRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.FirstOrDefaultAsync(
            new GetBallByBallRequestSpec(request.Id),
            cancellationToken);

        return entity ?? throw new NotFoundException($"BallByBall {request.Id} Not Found.");
    }
}
