using MatchOfficialEntity = FSH.WebApi.Domain.Cricket.MatchOfficials.MatchOfficial;

namespace FSH.WebApi.Application.Cricket.MatchOfficials;

public class UpdateMatchOfficialRequest : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string OfficialName { get; set; } = string.Empty;
    public string OfficialRole { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public string? Email { get; set; }
}

public class UpdateMatchOfficialRequestValidator : CustomValidator<UpdateMatchOfficialRequest>
{
    public UpdateMatchOfficialRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.OfficialName).NotEmpty();
        RuleFor(x => x.OfficialRole).NotEmpty();
    }
}

public class UpdateMatchOfficialRequestHandler : IRequestHandler<UpdateMatchOfficialRequest, Guid>
{
    private readonly IRepositoryWithEvents<MatchOfficialEntity> _repository;

    public UpdateMatchOfficialRequestHandler(IRepositoryWithEvents<MatchOfficialEntity> repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(UpdateMatchOfficialRequest request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);

        _ = entity ?? throw new NotFoundException("Match Official not found.");

        entity.Update(
            request.OfficialName,
            request.OfficialRole,
            request.MobileNumber,
            request.Email);

        await _repository.UpdateAsync(entity, cancellationToken);

        return entity.Id;
    }
}