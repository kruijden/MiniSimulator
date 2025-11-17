using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic
{
    /// <summary>
    /// This is main interface for a front end to simulate a tournament with several teams.
    /// </summary>
    public interface ISimulator
    {
        IList<TeamState> GetCurrentTeamStates();
        int InitializeSimulation();
        IList<MatchupResult> PlayRound();
    }
}