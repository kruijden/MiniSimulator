using AutoFixture;
using FluentAssertions;
using MiniSimulator.BusinessLogic;
using MiniSimulator.BusinessLogic.Matches;
using MiniSimulator.BusinessLogic.Models;
using MiniSimulator.BusinessLogic.Teams;
using Moq;

namespace MiniSimulator.UnitTests
{
    [TestClass]
    public sealed class SimulatorTests
    {
        private readonly Simulator simulator;
        private readonly Fixture fixture;
        private readonly Mock<IMatchResultGenerator> matchResultGenerator;
        private readonly Mock<IMatchupGenerator> matchupGenerator;

        public SimulatorTests()
        {
            this.fixture = new Fixture();
            this.matchResultGenerator = new Mock<IMatchResultGenerator>();
            this.matchupGenerator = new Mock<IMatchupGenerator>();
            var matchResultProcessor = new Mock<IMatchResultProcessor>();
            var teamRepository = new Mock<ITeamRepository>();
            simulator = new Simulator(matchupGenerator.Object,
                                      teamRepository.Object,
                                      matchResultGenerator.Object,
                                      matchResultProcessor.Object);
        }

        [TestMethod]
        public void PlayRound_Should_ReturnMatchResults()
        {
            // Arrange
            var matchupResults = this.fixture.CreateMany<MatchupResult>(2).ToList();
            this.matchResultGenerator.Setup(method => method.GenerateResults(It.IsAny<IList<Matchup>>())).Returns(matchupResults);
            // Act
            var results = simulator.PlayRound();
            // Assert
            results.Should().NotBeNull();
            results.Should().HaveCount(2);
            results.Should().Contain(matchupResults);
        }

        [TestMethod]
        public void PlayRound_Should_IncreaseRoundNumber()
        {
            // Arrange
            var matchUps = this.fixture.Build<Matchup>().With(m => m.RoundNumber, 1).CreateMany(2)
                                    .Concat(this.fixture.Build<Matchup>().With(m => m.RoundNumber, 2).CreateMany(2))
                                    .ToList();
            this.matchupGenerator.Setup(method => method.GenerateMatchups(It.IsAny<IList<Team>>())).Returns(matchUps);
            // Act
            simulator.InitializeSimulation();
            simulator.PlayRound();
            simulator.PlayRound();
            // Assert
            this.matchResultGenerator.Verify(method => method.GenerateResults(It.Is<IList<Matchup>>(matchups => matchups.All(matchup => matchup.RoundNumber == 2))), Times.Once);
        }

        [TestMethod]
        public void Initialize_Should_ResetSimulation()
        {
            // Arrange
            var matchUpsFirst = this.fixture.Build<Matchup>().With(m => m.RoundNumber, 1).With(m => m.HomeTeam, new Team("1", 0, 0, 0)).CreateMany(2)
                                    .Concat(this.fixture.Build<Matchup>().With(m => m.RoundNumber, 2).CreateMany(2))
                                    .ToList();
            var matchUpsSecond = this.fixture.Build<Matchup>().With(m => m.RoundNumber, 1).With(m => m.HomeTeam, new Team("2", 0, 0, 0)).CreateMany(2)
                                    .Concat(this.fixture.Build<Matchup>().With(m => m.RoundNumber, 2).CreateMany(2))
                                    .ToList();
            this.matchupGenerator.Setup(method => method.GenerateMatchups(It.IsAny<IList<Team>>())).Returns(matchUpsFirst);
            // Act
            simulator.InitializeSimulation();
            simulator.PlayRound();
            this.matchupGenerator.Setup(method => method.GenerateMatchups(It.IsAny<IList<Team>>())).Returns(matchUpsSecond);
            simulator.InitializeSimulation();
            simulator.PlayRound();
            // Assert
            this.matchResultGenerator.Verify(method => method.GenerateResults(It.Is<IList<Matchup>>(matchups => matchups.All(matchup => matchup.RoundNumber == 1))), Times.Exactly(2));
            this.matchResultGenerator.Verify(method => method.GenerateResults(It.Is<IList<Matchup>>(matchups => matchups.All(matchup => matchup.HomeTeam.Name == "1"))), Times.Once);
            this.matchResultGenerator.Verify(method => method.GenerateResults(It.Is<IList<Matchup>>(matchups => matchups.All(matchup => matchup.HomeTeam.Name == "2"))), Times.Once);
        }

        [TestMethod]
        public void Initialize_Should_ReturnNumberOfRounds()
        {
            // Arrange
            var matchUps = this.fixture.Build<Matchup>().CreateMany(10).ToList();
            this.matchupGenerator.Setup(method => method.GenerateMatchups(It.IsAny<IList<Team>>())).Returns(matchUps);
            // Act
            var rounds = simulator.InitializeSimulation();
            // Assert
            rounds.Should().Be(matchUps.Max(m => m.RoundNumber));
        }
    }
}
