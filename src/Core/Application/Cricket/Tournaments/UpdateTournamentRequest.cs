using FSH.WebApi.Domain.Cricket.Tournament;

namespace FSH.WebApi.Application.Cricket.Tournaments;

public class UpdateTournamentRequest : IRequest<Guid>
{
    public Guid Id { get; set; }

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

public class UpdateTournamentRequestValidator
    : CustomValidator<UpdateTournamentRequest>
{
    public UpdateTournamentRequestValidator()
    {
        RuleFor(p => p.Id).NotEmpty();

        RuleFor(p => p.Name)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.City)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(p => p.OrganizerName)
            .NotEmpty();

        RuleFor(p => p.OrganizerMobile)
            .NotEmpty();

        RuleFor(p => p.OrganizerEmail)
            .EmailAddress()
            .When(p => !string.IsNullOrWhiteSpace(p.OrganizerEmail));

        RuleFor(p => p.GroundId).NotEmpty();
        RuleFor(p => p.TournamentCategoryId).NotEmpty();
        RuleFor(p => p.BallTypeId).NotEmpty();
        RuleFor(p => p.PitchTypeId).NotEmpty();
        RuleFor(p => p.MatchTypeId).NotEmpty();

        RuleFor(p => p.EndDate)
            .GreaterThanOrEqualTo(p => p.StartDate);
    }
}

public class UpdateTournamentRequestHandler
    : IRequestHandler<UpdateTournamentRequest, Guid>
{
    private readonly IRepositoryWithEvents<Tournament> _repository;
    private readonly ICurrentUser _currentUser;
    private readonly IStringLocalizer _t;

    public UpdateTournamentRequestHandler(
        IRepositoryWithEvents<Tournament> repository,
        ICurrentUser currentUser,
        IStringLocalizer<UpdateTournamentRequestHandler> localizer)
    {
        _repository = repository;
        _currentUser = currentUser;
        _t = localizer;
    }

    public async Task<Guid> Handle(
        UpdateTournamentRequest request,
        CancellationToken cancellationToken)
    {
        var tournament = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        _ = tournament
            ?? throw new NotFoundException(
                _t["Tournament {0} Not Found.", request.Id]);

        if (tournament.OrganizerId != _currentUser.GetUserId().ToString())
        {
            throw new ForbiddenException("You cannot update this tournament.");
        }

        tournament.Update(
            request.Name,
            request.Description,
            request.Logo,
            request.Banner,
            request.City,
            request.GroundId,
            request.OrganizerName,
            request.OrganizerMobile,
            request.OrganizerEmail,
            request.StartDate,
            request.EndDate,
            request.TournamentCategoryId,
            request.BallTypeId,
            request.PitchTypeId,
            request.MatchTypeId);

        await _repository.UpdateAsync(tournament, cancellationToken);

        return tournament.Id;
    }
}
