using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.MatchSimulation
{
    /// <summary>
    /// This class is responsible for creating fouls for each team in a matchup based on their aggression.
    /// </summary>
    public class FoulSimulation : ISimulation
    {
        public MatchupResult Simulate(MatchupResult matchupResult)
        {
            if (matchupResult == null)
            {
                throw new SimulationException($"Exception in {nameof(ScoringSimulation)}. No matchup result provided.");
            }

            matchupResult.HomeTeam.RedCards = GenerateCards(matchupResult.HomeTeam.Team);
            matchupResult.AwayTeam.RedCards = GenerateCards(matchupResult.AwayTeam.Team);

            return matchupResult;
        }

        private static int GenerateCards(Team team)
        {
            double cardMultiplier = 1 + (team.Aggression) / 100;
            var theoreticalCards = new Random().Next(0, 2) * cardMultiplier;
            var cards = (int)Math.Round(theoreticalCards);
            return cards;
        }
    }
}
