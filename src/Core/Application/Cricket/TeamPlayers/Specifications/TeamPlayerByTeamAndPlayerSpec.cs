
using FSH.WebApi.Domain.Cricket.TeamPlayers;

namespace FSH.WebApi.Application.Cricket.TeamPlayers.Specifications;

public class TeamPlayerByTeamAndPlayerSpec : Specification<TeamPlayer>
{
    public TeamPlayerByTeamAndPlayerSpec(Guid teamId, Guid playerId)
    {
        Query
            .Where(x =>
                x.TeamId == teamId &&
                x.PlayerId == playerId &&
                !x.Deleted &&
                x.IsActive);
    }
}
