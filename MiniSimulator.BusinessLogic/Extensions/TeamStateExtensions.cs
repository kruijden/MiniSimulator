using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.Extensions
{
    /// <summary>
    /// To keep the TeamState class clean, this provides extension methods for comparing TeamState rankings.
    /// </summary>
    public static class TeamStateExtensions
    {
        public static int CompareOnScore(this TeamState teamState, TeamState otherTeam)
        {
            return teamState.Score.CompareTo(otherTeam.Score);
        }
        public static int CompareOnGoalDifference(this TeamState teamState, TeamState otherTeam)
        {
            return (teamState.For - teamState.Against).CompareTo(otherTeam.For - otherTeam.Against);
        }
        public static int CompareOnForGoals(this TeamState teamState, TeamState otherTeam)
        {
            return teamState.For.CompareTo(otherTeam.For);
        }
        public static int CompareOnMatchUpResult(this TeamState teamState, TeamState otherTeam)
        {
            var result = 0;
            // Look for the MatchupResult between this object and the other object
            var matchup = teamState.MatchUpResults.FirstOrDefault(m =>
                (m.HomeTeam.Team.Name == teamState.Team.Name && m.AwayTeam.Team.Name == otherTeam.Team.Name) ||
                (m.AwayTeam.Team.Name == teamState.Team.Name && m.HomeTeam.Team.Name == otherTeam.Team.Name));

            if (matchup != null)
            {
                // Compare based on the scores in the matchup
                if (matchup.HomeTeam.Team == teamState.Team)
                {
                    result = matchup.HomeTeam.Score.CompareTo(matchup.AwayTeam.Score);
                }
                else
                {
                    result = matchup.AwayTeam.Score.CompareTo(matchup.HomeTeam.Score);
                }
            }

            return result;
        }
    }
}
