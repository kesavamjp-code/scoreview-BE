using MatchOfficialEntity = FSH.WebApi.Domain.Cricket.MatchOfficials.MatchOfficial;

namespace FSH.WebApi.Application.Cricket.MatchOfficials;

public class CreateMatchOfficialRequest : IRequest<Guid>
{
    public Guid MatchId { get; set; }
    public string OfficialName { get; set; } = string.Empty;
    public string OfficialRole { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public string? Email { get; set; }
}

public class CreateMatchOfficialRequestValidator : CustomValidator<CreateMatchOfficialRequest>
{
    public CreateMatchOfficialRequestValidator()
    {
        RuleFor(x => x.MatchId).NotEmpty();
        RuleFor(x => x.OfficialName).NotEmpty();
        RuleFor(x => x.OfficialRole).NotEmpty();
    }
}

public class CreateMatchOfficialRequestHandler : IRequestHandler<CreateMatchOfficialRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchOfficialEntity> _repository;

    public CreateMatchOfficialRequestHandler(IRepositoryWithEvents<MatchOfficialEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateMatchOfficialRequest request, CancellationToken cancellationToken)
    {
        var entity = new MatchOfficialEntity(
            request.MatchId,
            request.OfficialName,
            request.OfficialRole,
            request.MobileNumber,
            request.Email);

        await _repository.AddAsync(entity, cancellationToken);

        return entity.Id;
    }
}