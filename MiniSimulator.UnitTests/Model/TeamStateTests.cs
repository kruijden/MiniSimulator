using FluentAssertions;
using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.UnitTests.Model
{
    [TestClass]
    public class TeamStateTests
    {
        [TestMethod]
        public void TeamWithMorePoints_Should_RankHigher()
        {
            // Arrange
            var teamStateWinner = this.GetTeamState("winner", 2, 2, 1);
            var teamStateLoser = this.GetTeamState("loser", 0, 1, 2);
            var teamStates = new List<TeamState> { teamStateLoser, teamStateWinner };
            // Act
            var results = teamStates.OrderByDescending(team => team);
            // Assert
            results.Should().HaveElementAt(0, teamStateWinner);
            results.Should().HaveElementAt(1, teamStateLoser);
        }

        [TestMethod]
        public void TeamWithEqualPoints_Should_RankOnGoalDifference()
        {
            // Arrange
            var teamState1 = this.GetTeamState("Ajax", 1, 6, 7);
            var teamState2 = this.GetTeamState("Heerenveen", 1, 6, 8);
            var teamState3 = this.GetTeamState("Ado", 1, 3, 12);
            var teamStates = new List<TeamState> { teamState3, teamState2, teamState1 };
            var matchUpResult1 = new MatchupResult(new TeamMatchResult(teamState1.Team) { Score = 0 }, new TeamMatchResult(teamState2.Team) { Score = 5 }, 1);
            var matchUpResult2 = new MatchupResult(new TeamMatchResult(teamState1.Team) { Score = 6 }, new TeamMatchResult(teamState3.Team) { Score = 0 }, 1);
            var matchUpResult3 = new MatchupResult(new TeamMatchResult(teamState2.Team) { Score = 1 }, new TeamMatchResult(teamState3.Team) { Score = 3 }, 1);
            var matchupResults = new List<MatchupResult> { matchUpResult1, matchUpResult2, matchUpResult3 };
            teamState1.MatchUpResults = matchupResults;
            teamState2.MatchUpResults = matchupResults;
            teamState3.MatchUpResults = matchupResults;

            // Act
            var results = teamStates.OrderByDescending(team => team);
            // Assert
            results.Should().HaveElementAt(0, teamState1);
            results.Should().HaveElementAt(1, teamState2);
            results.Should().HaveElementAt(2, teamState3);
        }

        [TestMethod]
        public void TeamWithEqualGoalDifference_Should_RankOnForGoals()
        {
            // Arrange
            var teamStateWinner = this.GetTeamState("winner", 2, 3, 1);
            var teamStateLoser = this.GetTeamState("loser", 2, 2, 0);
            var teamStates = new List<TeamState> { teamStateLoser, teamStateWinner };
            // Act
            var results = teamStates.OrderByDescending(team => team);
            // Assert
            results.Should().HaveElementAt(0, teamStateWinner);
            results.Should().HaveElementAt(1, teamStateLoser);
        }

        [TestMethod]
        public void TeamWithEqualForGoals_Should_RankOnHead2HeadResult()
        {
            // Arrange
            var teamStateWinner = this.GetTeamState("winner", 2, 3, 1);
            var teamStateLoser = this.GetTeamState("loser", 2, 3, 1);
            var matchUpResult = new MatchupResult(new TeamMatchResult(teamStateWinner.Team) { Score = 3 }, new TeamMatchResult(teamStateLoser.Team) { Score = 1 }, 1);
            teamStateWinner.MatchUpResults.Add(matchUpResult);
            teamStateLoser.MatchUpResults.Add(matchUpResult);

            var teamStates = new List<TeamState> { teamStateLoser, teamStateWinner };
            // Act
            var results = teamStates.OrderByDescending(team => team);
            // Assert
            results.Should().HaveElementAt(0, teamStateWinner);
            results.Should().HaveElementAt(1, teamStateLoser);
        }

        private TeamState GetTeamState(string name, int wins, int goalsFor, int goalsAgainst)
        {
            var result = new TeamState(new Team(name, 80, 70, 0))
            {
                Wins = wins,
                For = goalsFor,
                Against = goalsAgainst
            };

            return result;
        }
    }
}
