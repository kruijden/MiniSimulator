using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.Matches
{
    /// <summary>
    /// This interface is for generating match results.
    /// </summary>
    public interface IMatchResultGenerator
    {
        IList<MatchupResult> GenerateResults(IList<Matchup> matchups);
    }
}