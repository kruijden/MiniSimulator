namespace MiniSimulator.BusinessLogic.Models
{
    /// <summary>
    /// This is the result of a matchup between two teams for a specific round.
    /// </summary>
    public class MatchupResult(TeamMatchResult homeTeam, TeamMatchResult awayTeam, int roundNumber)
    {
        public TeamMatchResult HomeTeam { get; private set; } = homeTeam;
        public TeamMatchResult AwayTeam { get; private set; } = awayTeam;
        public int RoundNumber { get; private set; } = roundNumber;

        public override string ToString()
        {
            return $"Round {RoundNumber}: {HomeTeam} vs {AwayTeam}";
        }
    }
}
