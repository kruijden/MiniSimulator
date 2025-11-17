namespace MiniSimulator.BusinessLogic.Models
{
    /// <summary>
    /// This class keeps track of the result of a team in a match.
    /// </summary>
    public class TeamMatchResult(Team team)
    {
        public Team Team { get; private set; } = team;
        public int Score { get; set; }
        public int RedCards { get; set; }

        public override string ToString()
        {
            return $"{Team.Name} (score:{Score}, red cards:{RedCards})";
        }
    }
}
