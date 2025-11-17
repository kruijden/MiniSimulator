using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.Matches
{
    /// <summary>
    /// This interface is for updating a team's state based on match results.
    /// </summary>
    public interface IMatchResultProcessor
    {
        void ProcessResults(IList<MatchupResult> matchupResults);
    }
}