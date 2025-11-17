using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.MatchSimulation
{
    /// <summary>
    /// This class is responsible for creating scores for each team in a matchup based on their offesive and defensive capabilities.
    /// </summary>
    public class ScoringSimulation : ISimulation
    {
        public MatchupResult Simulate(MatchupResult matchupResult)
        {
            if (matchupResult == null)
            {
                throw new SimulationException($"Exception in {nameof(ScoringSimulation)}. No matchup result provided.");
            }

            matchupResult.HomeTeam.Score = GenerateScore(matchupResult.HomeTeam.Team, matchupResult.AwayTeam.Team);
            matchupResult.AwayTeam.Score = GenerateScore(matchupResult.AwayTeam.Team, matchupResult.HomeTeam.Team);

            return matchupResult;
        }

        private static int GenerateScore(Team attackers, Team defenders)
        {
            double attackAdvantage = 1 + (attackers.Offense - defenders.Defense) / 100;
            var theoreticalGoals = new Random().Next(0, 5) * attackAdvantage;
            var goals = (int)Math.Round(theoreticalGoals, MidpointRounding.AwayFromZero);
            return goals;
        }
    }
}
