using AutoFixture;
using FluentAssertions;
using MiniSimulator.BusinessLogic.Matches;
using MiniSimulator.BusinessLogic.MatchSimulation;
using MiniSimulator.BusinessLogic.Models;
using MiniSimulator.BusinessLogic.Teams;
using Moq;

namespace MiniSimulator.UnitTests.Matches
{
    [TestClass]
    public sealed class MatchResultProcessorTests
    {
        private readonly Fixture fixture;
        private readonly Mock<ITeamRepository> teamRepository;

        public MatchResultProcessorTests()
        {
            this.fixture = new Fixture();
            this.teamRepository = new Mock<ITeamRepository>();
        }

        [TestMethod]
        public void NothingToProcess_Should_DoNothing()
        {
            // Arrange
            var resultProcessor = new MatchResultProcessor(this.teamRepository.Object);
            // Act
            resultProcessor.ProcessResults([]);
            // Assert
            this.teamRepository.Verify(method => method.GetTeamState(It.IsAny<Team>()), Times.Never);
            this.teamRepository.Verify(method => method.StoreTeamState(It.IsAny<TeamState>()), Times.Never);
        }

        [TestMethod]
        public void ProcessedResults_Should_BeStored()
        {
            // Arrange
            var matchupResults = this.fixture.CreateMany<MatchupResult>(2).ToList();
            this.teamRepository.Setup(method => method.GetTeamState(It.IsAny<Team>())).Returns((Team team) => new TeamState(team));
            var resultProcessor = new MatchResultProcessor(this.teamRepository.Object);
            // Act
            resultProcessor.ProcessResults(matchupResults);
            // Assert
            this.teamRepository.Verify(method => method.StoreTeamState(It.IsAny<TeamState>()), Times.Exactly(4));
        }

        [TestMethod]
        public void ProcessingResults_Should_IncreasePlayedGames()
        {
            // Arrange
            var matchupResults = this.fixture.CreateMany<MatchupResult>(2).ToList();
            this.teamRepository.Setup(method => method.GetTeamState(It.IsAny<Team>())).Returns((Team team) => new TeamState(team));
            var resultProcessor = new MatchResultProcessor(this.teamRepository.Object);
            // Act
            resultProcessor.ProcessResults(matchupResults);
            // Assert
            this.teamRepository.Verify(method => method.StoreTeamState(It.Is<TeamState>(teamState => teamState.Played == 1)), Times.Exactly(4));
        }

        [TestMethod]
        public void ProcessingResults_Should_SetWinsAndLosses()
        {
            // Arrange
            var matchupResults = this.fixture.CreateMany<MatchupResult>(1).ToList();
            var referenceMatchup = matchupResults.First();
            var homeTeam = referenceMatchup.HomeTeam;
            var awayTeam = referenceMatchup.AwayTeam;
            homeTeam.Score = 3;
            awayTeam.Score = 1;
            this.teamRepository.Setup(method => method.GetTeamState(It.IsAny<Team>())).Returns((Team team) => new TeamState(team));
            var resultProcessor = new MatchResultProcessor(this.teamRepository.Object);
            // Act
            resultProcessor.ProcessResults(matchupResults);
            // Assert
            this.teamRepository.Verify(method => method.StoreTeamState(It.Is<TeamState>(teamState => 
                                                                        teamState.Wins == 1 && 
                                                                        teamState.Team.Name == homeTeam.Team.Name)), 
                                                                        Times.Once);
            this.teamRepository.Verify(method => method.StoreTeamState(It.Is<TeamState>(teamState => 
                                                                        teamState.Losses == 1 && 
                                                                        teamState.Team.Name == awayTeam.Team.Name)), 
                                                                        Times.Once);
        }

        [TestMethod]
        public void ProcessingResults_Should_SetDraws()
        {
            // Arrange
            var matchupResults = this.fixture.CreateMany<MatchupResult>(1).ToList();
            var referenceMatchup = matchupResults.First();
            var homeTeam = referenceMatchup.HomeTeam;
            var awayTeam = referenceMatchup.AwayTeam;
            homeTeam.Score = 3;
            awayTeam.Score = 3;
            this.teamRepository.Setup(method => method.GetTeamState(It.IsAny<Team>())).Returns((Team team) => new TeamState(team));
            var resultProcessor = new MatchResultProcessor(this.teamRepository.Object);
            // Act
            resultProcessor.ProcessResults(matchupResults);
            // Assert
            this.teamRepository.Verify(method => method.StoreTeamState(It.Is<TeamState>(teamState => teamState.Draws == 1)), Times.Exactly(2));
        }
    }
}
