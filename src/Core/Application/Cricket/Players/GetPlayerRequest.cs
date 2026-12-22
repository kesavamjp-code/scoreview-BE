using FSH.WebApi.Domain.Cricket.Players;

namespace FSH.WebApi.Application.Cricket.Players;

public class GetPlayerRequest : IRequest<PlayerDto>
{
    public Guid Id { get; set; }

    public GetPlayerRequest(Guid id)
    {
        Id = id;
    }
}

public class PlayerByIdSpec : Specification<Player, PlayerDto>, ISingleResultSpecification
{
    public PlayerByIdSpec(Guid id)
    {
        Query
            .Where(p => p.Id == id && !p.Deleted);
    }
}

public class GetPlayerRequestHandler : IRequestHandler<GetPlayerRequest, PlayerDto>
{
    private readonly IRepository<Player> _repository;
    private readonly IStringLocalizer<GetPlayerRequestHandler> _localizer;

    public GetPlayerRequestHandler(
        IRepository<Player> repository,
        IStringLocalizer<GetPlayerRequestHandler> localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<PlayerDto> Handle(
        GetPlayerRequest request,
        CancellationToken cancellationToken)
    {
        var player = await _repository.FirstOrDefaultAsync(
            new PlayerByIdSpec(request.Id),
            cancellationToken);

        _ = player ?? throw new NotFoundException(
            _localizer["Player not found."]);

        return player;
    }
}