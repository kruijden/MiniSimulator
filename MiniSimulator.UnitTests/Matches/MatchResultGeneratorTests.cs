using AutoFixture;
using FluentAssertions;
using MiniSimulator.BusinessLogic.Matches;
using MiniSimulator.BusinessLogic.MatchSimulation;
using MiniSimulator.BusinessLogic.Models;
using Moq;

namespace MiniSimulator.UnitTests.Matches
{
    [TestClass]
    public sealed class MatchResultGeneratorTests
    {
        private readonly Fixture fixture;

        public MatchResultGeneratorTests()
        {
            this.fixture = new Fixture();
        }

        [TestMethod]
        public void GeneratingResultsWithoutMatchUps_Should_ReturnNoResults()
        {
            // Arrange
            var mockedSimulator = new Mock<ISimulation>();
            var resultGenerator = new MatchResultGenerator([mockedSimulator.Object]);
            // Act
            var results = resultGenerator.GenerateResults([]);
            // Assert
            results.Should().NotBeNull();
            results.Should().HaveCount(0);
        }

        [TestMethod]
        public void EachMatchUp_Should_HaveResults()
        {
            // Arrange
            var matchup = this.fixture.CreateMany<Matchup>(2).ToList();
            var mockedSimulator = new Mock<ISimulation>();
            var resultGenerator = new MatchResultGenerator([mockedSimulator.Object]);
            // Act
            var results = resultGenerator.GenerateResults(matchup);
            // Assert
            results.Should().NotBeNull();
            results.Should().HaveCount(2);
        }

        [TestMethod]
        public void EachSimulator_Should_BeUsedForGeneration()
        {
            // Arrange
            var matchup = this.fixture.CreateMany<Matchup>(1).ToList();
            var mockedSimulator1 = new Mock<ISimulation>();
            var mockedSimulator2 = new Mock<ISimulation>();
            var resultGenerator = new MatchResultGenerator([mockedSimulator1.Object, mockedSimulator2.Object]);
            // Act
            resultGenerator.GenerateResults(matchup);
            // Assert
            mockedSimulator1.Verify(method => method.Simulate(It.IsAny<MatchupResult>()), Times.Once);
            mockedSimulator2.Verify(method => method.Simulate(It.IsAny<MatchupResult>()), Times.Once);
        }
    }
}
