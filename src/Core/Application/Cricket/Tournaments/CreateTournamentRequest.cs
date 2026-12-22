using FSH.WebApi.Domain.Cricket.Tournament;

namespace FSH.WebApi.Application.Cricket.Tournaments;

public class CreateTournamentRequest : IRequest<Guid>
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public string? Logo { get; set; }

    public string? Banner { get; set; }

    public string City { get; set; } = default!;

    public Guid GroundId { get; set; }

    public string OrganizerName { get; set; } = default!;

    public string OrganizerMobile { get; set; } = default!;

    public string? OrganizerEmail { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public Guid TournamentCategoryId { get; set; }

    public Guid BallTypeId { get; set; }

    public Guid PitchTypeId { get; set; }

    public Guid MatchTypeId { get; set; }
}

public class CreateTournamentRequestValidator
    : CustomValidator<CreateTournamentRequest>
{
    public CreateTournamentRequestValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.City)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.OrganizerName)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.OrganizerMobile)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(p => p.OrganizerEmail)
            .EmailAddress()
            .When(p => !string.IsNullOrWhiteSpace(p.OrganizerEmail));

        RuleFor(p => p.GroundId)
            .NotEmpty();

        RuleFor(p => p.TournamentCategoryId)
            .NotEmpty();

        RuleFor(p => p.BallTypeId)
            .NotEmpty();

        RuleFor(p => p.PitchTypeId)
            .NotEmpty();

        RuleFor(p => p.MatchTypeId)
            .NotEmpty();

        RuleFor(p => p.StartDate)
            .NotEmpty();

        RuleFor(p => p.EndDate)
            .GreaterThanOrEqualTo(p => p.StartDate)
            .WithMessage("End date must be greater than or equal to start date.");
    }
}

public class CreateTournamentRequestHandler
    : IRequestHandler<CreateTournamentRequest, Guid>
{
    private readonly IRepositoryWithEvents<Tournament> _repository;
    private readonly ICurrentUser _currentUser;

    public CreateTournamentRequestHandler(
        IRepositoryWithEvents<Tournament> repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(
        CreateTournamentRequest request,
        CancellationToken cancellationToken)
    {
        var tournament = new Tournament(
            request.Name,
            request.Description,
            request.Logo,
            request.Banner,
            request.City,
            request.GroundId,
            _currentUser.GetUserId().ToString(),
            request.OrganizerName,
            request.OrganizerMobile,
            request.OrganizerEmail,
            request.StartDate,
            request.EndDate,
            request.TournamentCategoryId,
            request.BallTypeId,
            request.PitchTypeId,
            request.MatchTypeId);

        await _repository.AddAsync(tournament, cancellationToken);

        return tournament.Id;
    }
}
