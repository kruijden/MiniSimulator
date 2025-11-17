using MiniSimulator.BusinessLogic.MatchSimulation;
using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.Matches
{
    /// <summary>
    /// This class is responsible for generating match results based on a set of simulations.
    /// </summary>
    public class MatchResultGenerator(IEnumerable<ISimulation> simulations) : IMatchResultGenerator
    {
        public IList<MatchupResult> GenerateResults(IList<Matchup> matchups)
        {
            var results = new List<MatchupResult>();

            foreach (var matchup in matchups)
            {
                var result = GetMatchupResult(matchup);
                results.Add(result);
            }

            return results;
        }

        private MatchupResult GetMatchupResult(Matchup matchup)
        {
            var result = new MatchupResult(new(matchup.AwayTeam), new(matchup.HomeTeam), matchup.RoundNumber);
            foreach (var simulation in simulations)
            {
                result = simulation.Simulate(result);
            }
            return result;
        }
    }
}
