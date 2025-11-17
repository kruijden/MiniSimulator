using FluentAssertions;
using MiniSimulator.BusinessLogic;
using MiniSimulator.BusinessLogic.MatchSimulation;
using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.UnitTests.Matches
{
    [TestClass]
    public sealed class FoulSimulationTests
    {
        [TestMethod]
        public void SimulatingWithoutMatches_Should_ThrowSimulationException()
        {
            // Arrange
            var foulSimulation = new FoulSimulation();
            // Act & Assert
            Assert.ThrowsException<SimulationException>(() => foulSimulation.Simulate(null));
        }

        [TestMethod]
        public void Simulation_Should_ProduceRedCardsBasedOnTeamAggression()
        {
            // Arrange
            var foulSimulation = new FoulSimulation();
            var iterations = 200;
            var aggressiveTeamRedCards = 0;
            var calmTeamRedCards = 0;

            // Act
            for (int i = 0; i < iterations; i++)
            {
                var matchUpResult = new MatchupResult(
                    new TeamMatchResult(new Team("AggressiveTeam", 90, 90, 90)),
                    new TeamMatchResult(new Team("CalmTeam", 10, 10, -10)),
                    roundNumber: 1);

                var result = foulSimulation.Simulate(matchUpResult);

                if (result.HomeTeam.RedCards > 0)
                    aggressiveTeamRedCards++;
                if (result.AwayTeam.RedCards > 0)
                    calmTeamRedCards++;
            }

            // Assert
            aggressiveTeamRedCards.Should().BeGreaterThan(calmTeamRedCards);
        }
    }
}
