using MiniSimulator.BusinessLogic.Models;
using MiniSimulator.BusinessLogic.Teams;

namespace MiniSimulator.BusinessLogic.Matches
{
    /// <summary>
    /// This class is responsible for updating a team's state based on match results.
    /// It handles the logic for wins, losses, draws, goals for, and goals against.
    /// </summary>
    public class MatchResultProcessor(ITeamRepository teamRepository) : IMatchResultProcessor
    {
        public void ProcessResults(IList<MatchupResult> matchupResults)
        {
            foreach (var matchup in matchupResults)
            {
                ProcessMatchupResult(matchup);
            }
        }

        private void ProcessMatchupResult(MatchupResult matchupResult)
        {
            var homeTeamState = teamRepository.GetTeamState(matchupResult.HomeTeam.Team);
            var awayTeamState = teamRepository.GetTeamState(matchupResult.AwayTeam.Team);

            homeTeamState.MatchUpResults.Add(matchupResult);
            awayTeamState.MatchUpResults.Add(matchupResult);

            ProcessTeamResult(homeTeamState, matchupResult.HomeTeam.Score, matchupResult.AwayTeam.Score);
            ProcessTeamResult(awayTeamState, matchupResult.AwayTeam.Score, matchupResult.HomeTeam.Score);
        }

        private void ProcessTeamResult(TeamState teamState, int goalsFor, int goalsAgainst)
        {
            teamState.Played++;
            teamState.For += goalsFor;
            teamState.Against += goalsAgainst;
            switch (goalsFor.CompareTo(goalsAgainst))
            {
                case 1:
                    teamState.Wins++;
                    break;
                case 0:
                    teamState.Draws++;
                    break;
                case -1:
                    teamState.Losses++;
                    break;
            }

            teamRepository.StoreTeamState(teamState);
        }
    }
}
