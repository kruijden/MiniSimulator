namespace MiniSimulator.BusinessLogic.Models
{
    /// <summary>
    /// This is the planned matchup to be played between two teams in a certain round.
    /// </summary>
    public class Matchup(Team homeTeam, Team awayTeam, int roundNumber)
    {
        public Team HomeTeam { get; set; } = homeTeam;
        public Team AwayTeam { get; set; } = awayTeam;
        public int RoundNumber { get; set; } = roundNumber;

        public override string ToString()
        {
            return $"Round {RoundNumber}: {HomeTeam} vs {AwayTeam}";
        }
    }
}
