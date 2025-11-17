using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.Teams
{
    /// <summary>
    /// This interface defines how teams can be managed with storage.
    /// </summary>
    public interface ITeamRepository
    {
        IList<Team> GetTeams();
        void StoreTeamState(TeamState teamState);
        TeamState GetTeamState(Team team);
        IList<TeamState> GetTeamStates();
        void Clear();
    }
}