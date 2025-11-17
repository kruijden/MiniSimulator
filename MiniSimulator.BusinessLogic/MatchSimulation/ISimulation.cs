using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.MatchSimulation
{
    public interface ISimulation
    {
        /// <summary>
        /// Generic interface for simulation rules.
        /// Each implementation is able to update a result based on its own logic.
        /// </summary>
        MatchupResult Simulate(MatchupResult matchupResult);
    }
}