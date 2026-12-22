using FSH.WebApi.Domain.Cricket.Players;

namespace FSH.WebApi.Application.Cricket.Players;

public class UpdatePlayerRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

    public string PlayerName { get; set; } = default!;
    public string? ShortName { get; set; }
    public string? ProfileImage { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? City { get; set; }
    public string? BattingStyle { get; set; }
    public string? BowlingStyle { get; set; }
    public string? PlayerRole { get; set; }
}

public class UpdatePlayerRequestValidator : CustomValidator<UpdatePlayerRequest>
{
    public UpdatePlayerRequestValidator()
    {
        RuleFor(p => p.Id).NotEmpty();

        RuleFor(p => p.PlayerName)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.ShortName).MaximumLength(100);
        RuleFor(p => p.ProfileImage).MaximumLength(2048);
        RuleFor(p => p.Gender).MaximumLength(20);
        RuleFor(p => p.Mobile).MaximumLength(20);
        RuleFor(p => p.Email).MaximumLength(256);
        RuleFor(p => p.Email)
            .EmailAddress()
            .When(p => !string.IsNullOrEmpty(p.Email));

        RuleFor(p => p.City).MaximumLength(256);
        RuleFor(p => p.BattingStyle).MaximumLength(100);
        RuleFor(p => p.BowlingStyle).MaximumLength(100);
        RuleFor(p => p.PlayerRole).MaximumLength(100);

        RuleFor(p => p.DateOfBirth)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .When(p => p.DateOfBirth.HasValue);
    }
}

public class UpdatePlayerRequestHandler : IRequestHandler<UpdatePlayerRequest, Guid>
{
    private readonly IRepositoryWithEvents<Player> _repository;

    public UpdatePlayerRequestHandler(IRepositoryWithEvents<Player> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        UpdatePlayerRequest request,
        CancellationToken cancellationToken)
    {
        var player = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = player ?? throw new NotFoundException("Player not found.");

        if (player.Deleted)
        {
            throw new NotFoundException("Player not found.");
        }

        player.Update(
            request.PlayerName,
            request.ShortName,
            request.ProfileImage,
            request.DateOfBirth,
            request.Gender,
            request.Mobile,
            request.Email,
            request.City,
            request.BattingStyle,
            request.BowlingStyle,
            request.PlayerRole);

        await _repository.UpdateAsync(player, cancellationToken);

        return player.Id;
    }
}