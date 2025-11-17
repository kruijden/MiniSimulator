using FluentAssertions;
using MiniSimulator.BusinessLogic.Matches;
using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.UnitTests.Matches
{
    [TestClass]
    public sealed class BasicMatchupGeneratorTests
    {
        private const string AdoTeamName = "Ado";
        private const string AjaxTeamName = "Ajax";
        private const string FeyenoordTeamName = "Feyenoord";
        private const string PSVTeamName = "PSV";

        [TestMethod]
        public void GeneratingMatchUpWithoutTeams_Should_ReturnNoMatchups()
        {
            // Arrange
            var simulator = new BasicMatchupGenerator();
            // Act
            var results = simulator.GenerateMatchups([]);
            // Assert
            results.Should().NotBeNull();
            results.Should().HaveCount(0);
        }

        [TestMethod]
        public void GeneratingMatchUpWith1Team_Should_ReturnNoMatchups()
        {
            // Arrange
            var simulator = new BasicMatchupGenerator();
            // Act
            var results = simulator.GenerateMatchups([new(AdoTeamName, 0, 0, 0)]);
            // Assert
            results.Should().NotBeNull();
            results.Should().HaveCount(0);
        }

        [TestMethod]
        public void GeneratingMatchUps_Should_ReturnCorrectNumberOfMatchups()
        {
            // Arrange
            var simulator = new BasicMatchupGenerator();
            // Act
            var results = simulator.GenerateMatchups(GetTeams());
            // Assert
            results.Should().NotBeNull();
            results.Should().HaveCount(6);
        }

        [TestMethod]
        public void EachTeam_Should_PlayHomeAtLeastOnce()
        {
            // Arrange
            var simulator = new BasicMatchupGenerator();
            // Act
            var results = simulator.GenerateMatchups(GetTeams());
            // Assert
            results.Should().NotBeNull();
            results.Where(matchup => matchup.HomeTeam.Name == AdoTeamName).Should().HaveCountGreaterThan(0);
            results.Where(matchup => matchup.HomeTeam.Name == AjaxTeamName).Should().HaveCountGreaterThan(0);
            results.Where(matchup => matchup.HomeTeam.Name == FeyenoordTeamName).Should().HaveCountGreaterThan(0);
            results.Where(matchup => matchup.HomeTeam.Name == PSVTeamName).Should().HaveCountGreaterThan(0);
        }

        [TestMethod]
        public void EachTeam_Should_PlayAwayAtLeastOnce()
        {
            // Arrange
            var simulator = new BasicMatchupGenerator();
            // Act
            var results = simulator.GenerateMatchups(GetTeams());
            // Assert
            results.Should().NotBeNull();
            results.Where(matchup => matchup.AwayTeam.Name == AdoTeamName).Should().HaveCountGreaterThan(0);
            results.Where(matchup => matchup.AwayTeam.Name == AjaxTeamName).Should().HaveCountGreaterThan(0);
            results.Where(matchup => matchup.AwayTeam.Name == FeyenoordTeamName).Should().HaveCountGreaterThan(0);
            results.Where(matchup => matchup.AwayTeam.Name == PSVTeamName).Should().HaveCountGreaterThan(0);
        }

        [TestMethod]
        public void EachTeam_Should_PlayOnceEachRound()
        {
            // Arrange
            var simulator = new BasicMatchupGenerator();
            // Act
            var results = simulator.GenerateMatchups(GetTeams());
            // Assert
            results.Should().NotBeNull();
            var roundOneMatches = results.Where(matchUp => matchUp.RoundNumber == 1);
            roundOneMatches.Where(matchup => matchup.AwayTeam.Name == AdoTeamName || matchup.HomeTeam.Name == AdoTeamName).Should().HaveCount(1);
            roundOneMatches.Where(matchup => matchup.AwayTeam.Name == AjaxTeamName || matchup.HomeTeam.Name == AjaxTeamName).Should().HaveCount(1);
            roundOneMatches.Where(matchup => matchup.AwayTeam.Name == FeyenoordTeamName || matchup.HomeTeam.Name == FeyenoordTeamName).Should().HaveCount(1);
            roundOneMatches.Where(matchup => matchup.AwayTeam.Name == PSVTeamName || matchup.HomeTeam.Name == PSVTeamName).Should().HaveCount(1);
        }

        private static IList<Team> GetTeams() =>
        [
            new Team(AdoTeamName, 0, 0, 0),
            new Team(AjaxTeamName, 0, 0, 0),
            new Team(FeyenoordTeamName, 0, 0, 0),
            new Team(PSVTeamName, 0, 0, 0)
        ];
    }
}
