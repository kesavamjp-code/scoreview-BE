
using FSH.WebApi.Domain.Cricket.Matches;
using FSH.WebApi.Domain.Cricket.TeamPlayers;
using FSH.WebApi.Application.Cricket.TeamPlayers.Specifications;
using MatchPlayingXIEntity = FSH.WebApi.Domain.Cricket.MatchPlayingXI.MatchPlayingXI;

namespace FSH.WebApi.Application.Cricket.MatchPlayingXI;

public class CreateMatchPlayingXIRequest : IRequest<Guid>
{
    public Guid MatchId { get; set; }
    public Guid TeamId { get; set; }
    public Guid PlayerId { get; set; }

    public int BattingOrder { get; set; }

    public bool IsCaptain { get; set; }
    public bool IsWicketKeeper { get; set; }
    public bool IsSubstitute { get; set; }
}

public class CreateMatchPlayingXIRequestValidator
    : CustomValidator<CreateMatchPlayingXIRequest>
{
    public CreateMatchPlayingXIRequestValidator()
    {
        RuleFor(x => x.MatchId)
            .NotEmpty();

        RuleFor(x => x.TeamId)
            .NotEmpty();

        RuleFor(x => x.PlayerId)
            .NotEmpty();

        RuleFor(x => x.BattingOrder)
            .GreaterThan(0);
    }
}

public class CreateMatchPlayingXIRequestHandler
    : IRequestHandler<CreateMatchPlayingXIRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchPlayingXIEntity> _repository;
    private readonly IReadRepository<Match> _matchRepository;
    private readonly IReadRepository<TeamPlayer> _teamPlayerRepository;

    public CreateMatchPlayingXIRequestHandler(
        IRepositoryWithEvents<MatchPlayingXIEntity> repository,
        IReadRepository<Match> matchRepository,
        IReadRepository<TeamPlayer> teamPlayerRepository)
    {
        _repository = repository;
        _matchRepository = matchRepository;
        _teamPlayerRepository = teamPlayerRepository;
    }

    public async Task<Guid> Handle(
        CreateMatchPlayingXIRequest request,
        CancellationToken cancellationToken)
    {
        var match = await _matchRepository.GetByIdAsync(
            request.MatchId,
            cancellationToken);

        _ = match ?? throw new NotFoundException(
            $"Match {request.MatchId} Not Found.");

        if (match.Deleted || !match.IsActive)
        {
            throw new ConflictException("Match is not active.");
        }

        if (request.TeamId != match.TeamAId &&
            request.TeamId != match.TeamBId)
        {
            throw new ConflictException(
                "Selected team does not belong to this match.");
        }

        var teamPlayer = await _teamPlayerRepository.FirstOrDefaultAsync(
            new TeamPlayerByTeamAndPlayerSpec(
                request.TeamId,
                request.PlayerId),
            cancellationToken);

        if (teamPlayer is null || teamPlayer.Deleted || !teamPlayer.IsActive)
        {
            throw new ConflictException(
                "Selected player is not an active member of this team.");
        }

        var entity = new MatchPlayingXIEntity(
            request.MatchId,
            request.TeamId,
            request.PlayerId,
            request.BattingOrder,
            request.IsCaptain,
            request.IsWicketKeeper,
            request.IsSubstitute);

        await _repository.AddAsync(entity, cancellationToken);

        return entity.Id;
    }
}
