using FluentAssertions;
using MiniSimulator.BusinessLogic;
using MiniSimulator.BusinessLogic.MatchSimulation;
using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.UnitTests.Matches
{
    [TestClass]
    public sealed class ScoringSimulationTests
    {
        [TestMethod]
        public void SimulatingWithoutMatches_Should_ThrowSimulationException()
        {
            // Arrange
            var scoringSimulation = new ScoringSimulation();
            // Act & Assert
            Assert.ThrowsException<SimulationException>(() => scoringSimulation.Simulate(null));
        }

        [TestMethod]
        public void Simulation_Should_ProduceGoalsBasedOnTeamStrengths()
        {
            // Arrange
            var scoringSimulation = new ScoringSimulation();
            var iterations = 200;
            var strongTeamWins = 0;

            // Act
            for (int i = 0; i < iterations; i++)
            {
                var matchUpResult = new MatchupResult(
                    new TeamMatchResult(new Team("StrongTeam", 90, 90, 0)),
                    new TeamMatchResult(new Team("WeakTeam", 10, 10, 0)),
                    roundNumber: 1);

                var result = scoringSimulation.Simulate(matchUpResult);

                if (result.HomeTeam.Score > result.AwayTeam.Score)
                    strongTeamWins++;
            }

            // Assert
            strongTeamWins.Should().BeGreaterThan(iterations / 2);
        }
    }
}
