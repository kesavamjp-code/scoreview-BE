
using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;

namespace FSH.WebApi.Application.Cricket.MatchPlayingXI;

public class UpdateMatchPlayingXIRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public int BattingOrder { get; set; }

    public bool IsCaptain { get; set; }
    public bool IsWicketKeeper { get; set; }
    public bool IsSubstitute { get; set; }
}

public class UpdateMatchPlayingXIRequestValidator
    : CustomValidator<UpdateMatchPlayingXIRequest>
{
    public UpdateMatchPlayingXIRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.BattingOrder)
            .GreaterThan(0);
    }
}

public class UpdateMatchPlayingXIRequestHandler
    : IRequestHandler<UpdateMatchPlayingXIRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchPlayingXIEntity> _repository;

    public UpdateMatchPlayingXIRequestHandler(
        IRepositoryWithEvents<MatchPlayingXIEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        UpdateMatchPlayingXIRequest request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = entity ?? throw new NotFoundException(
            $"Match Playing XI {request.Id} Not Found.");

        if (entity.Deleted)
        {
            throw new NotFoundException(
                $"Match Playing XI {request.Id} Not Found.");
        }

        entity.Update(
            request.BattingOrder,
            request.IsCaptain,
            request.IsWicketKeeper,
            request.IsSubstitute);

        await _repository.UpdateAsync(entity, cancellationToken);

        return entity.Id;
    }
}
