using FSH.WebApi.Domain.Cricket.Masters;
using MatchType = FSH.WebApi.Domain.Cricket.Masters.MatchType;
using FSH.WebApi.Domain.Cricket.Players;
using FSH.WebApi.Domain.Cricket.TeamPlayers;
using FSH.WebApi.Domain.Cricket.Teams;
using FSH.WebApi.Domain.Cricket.TeamSlotBookings;
using FSH.WebApi.Domain.Cricket.TeamSlots;
using FSH.WebApi.Domain.Cricket.Tournament;
using FSH.WebApi.Domain.Cricket.TournamentGroups;
using FSH.WebApi.Domain.Cricket.TournamentGroupTeams;
using FSH.WebApi.Domain.Cricket.TournamentRegistrations;
using FSH.WebApi.Domain.Cricket.TournamentTeams;
using TournamentRulesEntity = FSH.WebApi.Domain.Cricket.TournamentRules.TournamentRules;

namespace FSH.WebApi.Application.Cricket.Tournaments;

public class TournamentAppliedPlayerDetailDto : IDto
{
    public Guid PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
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
    public int JerseyNumber { get; set; }
    public bool IsCaptain { get; set; }
    public bool IsWicketKeeper { get; set; }
    public bool IsActive { get; set; }
}

public class TournamentAppliedTeamDetailDto : IDto
{
    public Guid TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? Logo { get; set; }
    public string City { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string ContactMobile { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }

    // Registration & Slot Booking details
    public Guid? RegistrationId { get; set; }
    public string RegistrationStatus { get; set; } = "Approved";
    public string? RegistrationSource { get; set; }
    public DateTime? RegistrationDate { get; set; }
    public bool EntryFeePaid { get; set; }
    public decimal? EntryFeeAmount { get; set; }
    public string? PaymentReference { get; set; }
    public string? RejectionReason { get; set; }
    public string? Remarks { get; set; }

    public Guid? SlotBookingId { get; set; }
    public int? SlotNumber { get; set; }
    public string? SlotBookingStatus { get; set; }

    // Group assignment
    public Guid? TournamentGroupId { get; set; }
    public string? GroupName { get; set; }
    public int? SeedNumber { get; set; }
    public bool IsQualified { get; set; }

    public int PlayerCount => Players.Count;
    public List<TournamentAppliedPlayerDetailDto> Players { get; set; } = new();
}

public class TournamentAnnouncementOverviewDto : IDto
{
    public Guid TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Logo { get; set; }
    public string? Banner { get; set; }
    public string City { get; set; } = string.Empty;
    public Guid GroundId { get; set; }
    public string? GroundName { get; set; }
    public string OrganizerName { get; set; } = string.Empty;
    public string OrganizerMobile { get; set; } = string.Empty;
    public string? OrganizerEmail { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? CategoryName { get; set; }
    public string? BallTypeName { get; set; }
    public string? PitchTypeName { get; set; }
    public string? MatchTypeName { get; set; }
    public string? Format { get; set; }
    public int? OversPerInnings { get; set; }
    public int TotalSlots { get; set; }
    public int BookedSlots { get; set; }
    public int AvailableSlots { get; set; }
    public decimal EntryFee { get; set; }
    public string? SlotStatus { get; set; }
    public DateTime? RegistrationOpenDate { get; set; }
    public DateTime? RegistrationCloseDate { get; set; }
    public string? RulesDescription { get; set; }

    public int TotalAppliedTeams { get; set; }
    public int ApprovedTeamsCount { get; set; }
    public int PendingTeamsCount { get; set; }
    public int RejectedTeamsCount { get; set; }
    public int TotalPlayersCount { get; set; }

    public List<TournamentAppliedTeamDetailDto> AppliedTeams { get; set; } = new();
}

public class GetTournamentTeamsWithPlayersRequest : IRequest<List<TournamentAppliedTeamDetailDto>>
{
    public Guid TournamentId { get; set; }
    public string? Status { get; set; }

    public GetTournamentTeamsWithPlayersRequest(Guid tournamentId, string? status = null)
    {
        TournamentId = tournamentId;
        Status = status;
    }
}

public class GetTournamentAnnouncementOverviewRequest : IRequest<TournamentAnnouncementOverviewDto>
{
    public Guid TournamentId { get; set; }
    public string? Status { get; set; }

    public GetTournamentAnnouncementOverviewRequest(Guid tournamentId, string? status = null)
    {
        TournamentId = tournamentId;
        Status = status;
    }
}

public class TournamentDetailsQueryHandlers :
    IRequestHandler<GetTournamentTeamsWithPlayersRequest, List<TournamentAppliedTeamDetailDto>>,
    IRequestHandler<GetTournamentAnnouncementOverviewRequest, TournamentAnnouncementOverviewDto>
{
    private readonly IReadRepository<Tournament> _tournamentRepo;
    private readonly IReadRepository<TournamentRegistration> _registrationRepo;
    private readonly IReadRepository<TournamentTeam> _tournamentTeamRepo;
    private readonly IReadRepository<TeamSlot> _slotRepo;
    private readonly IReadRepository<TeamSlotBooking> _bookingRepo;
    private readonly IReadRepository<TournamentGroup> _groupRepo;
    private readonly IReadRepository<TournamentGroupTeam> _groupTeamRepo;
    private readonly IReadRepository<TournamentRulesEntity> _rulesRepo;
    private readonly IReadRepository<Team> _teamRepo;
    private readonly IReadRepository<TeamPlayer> _teamPlayerRepo;
    private readonly IReadRepository<Player> _playerRepo;
    private readonly IReadRepository<Ground> _groundRepo;
    private readonly IReadRepository<TournamentCategory> _categoryRepo;
    private readonly IReadRepository<BallType> _ballTypeRepo;
    private readonly IReadRepository<PitchType> _pitchTypeRepo;
    private readonly IReadRepository<MatchType> _matchTypeRepo;

    public TournamentDetailsQueryHandlers(
        IReadRepository<Tournament> tournamentRepo,
        IReadRepository<TournamentRegistration> registrationRepo,
        IReadRepository<TournamentTeam> tournamentTeamRepo,
        IReadRepository<TeamSlot> slotRepo,
        IReadRepository<TeamSlotBooking> bookingRepo,
        IReadRepository<TournamentGroup> groupRepo,
        IReadRepository<TournamentGroupTeam> groupTeamRepo,
        IReadRepository<TournamentRulesEntity> rulesRepo,
        IReadRepository<Team> teamRepo,
        IReadRepository<TeamPlayer> teamPlayerRepo,
        IReadRepository<Player> playerRepo,
        IReadRepository<Ground> groundRepo,
        IReadRepository<TournamentCategory> categoryRepo,
        IReadRepository<BallType> ballTypeRepo,
        IReadRepository<PitchType> pitchTypeRepo,
        IReadRepository<MatchType> matchTypeRepo)
    {
        _tournamentRepo = tournamentRepo;
        _registrationRepo = registrationRepo;
        _tournamentTeamRepo = tournamentTeamRepo;
        _slotRepo = slotRepo;
        _bookingRepo = bookingRepo;
        _groupRepo = groupRepo;
        _groupTeamRepo = groupTeamRepo;
        _rulesRepo = rulesRepo;
        _teamRepo = teamRepo;
        _teamPlayerRepo = teamPlayerRepo;
        _playerRepo = playerRepo;
        _groundRepo = groundRepo;
        _categoryRepo = categoryRepo;
        _ballTypeRepo = ballTypeRepo;
        _pitchTypeRepo = pitchTypeRepo;
        _matchTypeRepo = matchTypeRepo;
    }

    public Task<List<TournamentAppliedTeamDetailDto>> Handle(
        GetTournamentTeamsWithPlayersRequest request,
        CancellationToken cancellationToken) =>
        BuildAppliedTeamsAsync(request.TournamentId, request.Status, cancellationToken);

    public async Task<TournamentAnnouncementOverviewDto> Handle(
        GetTournamentAnnouncementOverviewRequest request,
        CancellationToken cancellationToken)
    {
        var tournament = await _tournamentRepo.GetByIdAsync(request.TournamentId, cancellationToken);
        if (tournament is null || tournament.Deleted)
        {
            throw new NotFoundException($"Tournament {request.TournamentId} not found.");
        }

        var allAppliedTeams = await BuildAppliedTeamsAsync(request.TournamentId, null, cancellationToken);
        var filteredTeams = FilterByStatus(allAppliedTeams, request.Status);

        var slot = (await _slotRepo.ListAsync(cancellationToken))
            .FirstOrDefault(s => !s.Deleted && s.TournamentId == tournament.Id);
        var rules = (await _rulesRepo.ListAsync(cancellationToken))
            .FirstOrDefault(r => !r.Deleted && r.TournamentId == tournament.Id);

        var ground = await _groundRepo.GetByIdAsync(tournament.GroundId, cancellationToken);
        var category = await _categoryRepo.GetByIdAsync(tournament.TournamentCategoryId, cancellationToken);
        var ballType = await _ballTypeRepo.GetByIdAsync(tournament.BallTypeId, cancellationToken);
        var pitchType = await _pitchTypeRepo.GetByIdAsync(tournament.PitchTypeId, cancellationToken);
        var matchType = await _matchTypeRepo.GetByIdAsync(tournament.MatchTypeId, cancellationToken);

        return new TournamentAnnouncementOverviewDto
        {
            TournamentId = tournament.Id,
            Name = tournament.Name,
            Description = tournament.Description,
            Logo = tournament.Logo,
            Banner = tournament.Banner,
            City = tournament.City,
            GroundId = tournament.GroundId,
            GroundName = ground?.Name,
            OrganizerName = tournament.OrganizerName,
            OrganizerMobile = tournament.OrganizerMobile,
            OrganizerEmail = tournament.OrganizerEmail,
            StartDate = tournament.StartDate,
            EndDate = tournament.EndDate,
            CategoryName = category?.Name,
            BallTypeName = ballType?.Name,
            PitchTypeName = pitchType?.Name,
            MatchTypeName = matchType?.Name,
            Format = rules?.Format ?? matchType?.Name,
            OversPerInnings = rules?.OversPerInnings ?? matchType?.DefaultOvers,
            TotalSlots = slot?.TotalSlots ?? 0,
            BookedSlots = slot?.BookedSlots ?? 0,
            AvailableSlots = slot?.AvailableSlots ?? 0,
            EntryFee = slot?.EntryFee ?? 0,
            SlotStatus = slot?.SlotStatus,
            RegistrationOpenDate = slot?.RegistrationOpenDate,
            RegistrationCloseDate = slot?.RegistrationCloseDate,
            RulesDescription = rules?.RulesDescription,
            TotalAppliedTeams = allAppliedTeams.Count,
            ApprovedTeamsCount = allAppliedTeams.Count(t => string.Equals(t.RegistrationStatus, "Approved", StringComparison.OrdinalIgnoreCase)),
            PendingTeamsCount = allAppliedTeams.Count(t => string.Equals(t.RegistrationStatus, "Pending", StringComparison.OrdinalIgnoreCase)),
            RejectedTeamsCount = allAppliedTeams.Count(t => string.Equals(t.RegistrationStatus, "Rejected", StringComparison.OrdinalIgnoreCase)),
            TotalPlayersCount = allAppliedTeams.Sum(t => t.Players.Count),
            AppliedTeams = filteredTeams
        };
    }

    private async Task<List<TournamentAppliedTeamDetailDto>> BuildAppliedTeamsAsync(
        Guid tournamentId,
        string? statusFilter,
        CancellationToken cancellationToken)
    {
        var tournament = await _tournamentRepo.GetByIdAsync(tournamentId, cancellationToken);
        if (tournament is null || tournament.Deleted)
        {
            throw new NotFoundException($"Tournament {tournamentId} not found.");
        }

        var registrations = (await _registrationRepo.ListAsync(cancellationToken))
            .Where(r => !r.Deleted && r.TournamentId == tournamentId)
            .ToList();

        var tournamentTeams = (await _tournamentTeamRepo.ListAsync(cancellationToken))
            .Where(tt => !tt.Deleted && tt.TournamentId == tournamentId)
            .ToList();

        var bookings = (await _bookingRepo.ListAsync(cancellationToken))
            .Where(b => !b.Deleted && b.TournamentId == tournamentId)
            .OrderByDescending(b => b.BookingDate)
            .ToList();

        var groups = (await _groupRepo.ListAsync(cancellationToken))
            .Where(g => !g.Deleted && g.TournamentId == tournamentId)
            .ToDictionary(g => g.Id, g => g.GroupName);

        var groupTeams = (await _groupTeamRepo.ListAsync(cancellationToken))
            .Where(gt => !gt.Deleted && gt.TournamentId == tournamentId)
            .ToList();

        var teamIds = registrations.Select(r => r.TeamId)
            .Union(tournamentTeams.Select(tt => tt.TeamId))
            .Union(bookings.Select(b => b.TeamId))
            .Distinct()
            .ToList();

        var teams = (await _teamRepo.ListAsync(cancellationToken))
            .Where(t => !t.Deleted && teamIds.Contains(t.Id))
            .ToDictionary(t => t.Id);

        var teamPlayers = (await _teamPlayerRepo.ListAsync(cancellationToken))
            .Where(tp => !tp.Deleted && teamIds.Contains(tp.TeamId))
            .ToList();

        var playerIds = teamPlayers.Select(tp => tp.PlayerId).Distinct().ToHashSet();
        var players = (await _playerRepo.ListAsync(cancellationToken))
            .Where(p => !p.Deleted && playerIds.Contains(p.Id))
            .ToDictionary(p => p.Id);

        var result = new List<TournamentAppliedTeamDetailDto>();

        foreach (Guid teamId in teamIds)
        {
            if (!teams.TryGetValue(teamId, out var team))
            {
                continue;
            }

            var reg = registrations
                .Where(r => r.TeamId == teamId)
                .OrderByDescending(r => r.RegistrationDate)
                .FirstOrDefault();

            var booking = bookings.FirstOrDefault(b => b.TeamId == teamId);
            var gt = groupTeams.FirstOrDefault(x => x.TeamId == teamId);

            string status = reg?.Status
                ?? (tournamentTeams.Any(tt => tt.TeamId == teamId) ? "Approved" : booking?.BookingStatus ?? "Registered");

            var squad = teamPlayers
                .Where(tp => tp.TeamId == teamId && players.ContainsKey(tp.PlayerId))
                .OrderBy(tp => tp.JerseyNumber)
                .Select(tp =>
                {
                    var p = players[tp.PlayerId];
                    return new TournamentAppliedPlayerDetailDto
                    {
                        PlayerId = p.Id,
                        PlayerName = p.PlayerName,
                        ShortName = p.ShortName,
                        ProfileImage = p.ProfileImage,
                        DateOfBirth = p.DateOfBirth,
                        Gender = p.Gender,
                        Mobile = p.Mobile,
                        Email = p.Email,
                        City = p.City,
                        BattingStyle = p.BattingStyle,
                        BowlingStyle = p.BowlingStyle,
                        PlayerRole = p.PlayerRole,
                        JerseyNumber = tp.JerseyNumber,
                        IsCaptain = tp.IsCaptain,
                        IsWicketKeeper = tp.IsWicketKeeper,
                        IsActive = tp.IsActive && p.IsActive
                    };
                })
                .ToList();

            result.Add(new TournamentAppliedTeamDetailDto
            {
                TeamId = team.Id,
                TeamName = team.Name,
                ShortName = team.ShortName,
                Logo = team.Logo,
                City = team.City,
                ContactPerson = reg?.ContactPerson ?? team.ContactPerson,
                ContactMobile = reg?.ContactMobile ?? team.ContactMobile,
                ContactEmail = reg?.ContactEmail ?? team.ContactEmail,
                RegistrationId = reg?.Id,
                RegistrationStatus = status,
                RegistrationSource = reg?.RegistrationSource,
                RegistrationDate = reg?.RegistrationDate,
                EntryFeePaid = reg?.EntryFeePaid ?? false,
                EntryFeeAmount = reg?.EntryFeeAmount ?? booking?.AmountPaid,
                PaymentReference = reg?.PaymentReference ?? booking?.PaymentReference,
                RejectionReason = reg?.RejectionReason,
                Remarks = reg?.Remarks ?? booking?.Remarks,
                SlotBookingId = booking?.Id,
                SlotNumber = booking?.SlotNumber,
                SlotBookingStatus = booking?.BookingStatus,
                TournamentGroupId = gt?.TournamentGroupId,
                GroupName = gt is not null && groups.TryGetValue(gt.TournamentGroupId, out var gn) ? gn : null,
                SeedNumber = gt?.SeedNumber,
                IsQualified = gt?.IsQualified ?? false,
                Players = squad
            });
        }

        return FilterByStatus(
            result.OrderBy(t => t.SlotNumber ?? int.MaxValue).ThenBy(t => t.TeamName).ToList(),
            statusFilter);
    }

    private static List<TournamentAppliedTeamDetailDto> FilterByStatus(
        List<TournamentAppliedTeamDetailDto> list,
        string? status)
    {
        if (string.IsNullOrWhiteSpace(status) || string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
        {
            return list;
        }

        return list.Where(t => string.Equals(t.RegistrationStatus, status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
