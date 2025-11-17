using MiniSimulator.BusinessLogic.Extensions;

namespace MiniSimulator.BusinessLogic.Models
{
    /// <summary>
    /// Represents the current state of a team in the league.
    /// I'm in doubt about this class. Using the IComparable makes it easy to sort the rankings, however it doesn't feel very easy to extend.
    /// Then again, the rules for ranking teams are quite fixed I would assume.
    /// </summary>
    public class TeamState(Team team) : IComparable
    {
        public Team Team { get; private set; } = team;
        public int Played { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public int For { get; set; }
        public int Against { get; set; }
        public int Score { get => Wins * 3 + Draws; }

        public IList<MatchupResult> MatchUpResults { get; set; } = [];

        public override string ToString()
        {
            return $"{Team.Name} - {Played} - {Wins} - {Draws} - {Losses} - {For} - {Against} - {For - Against} - {Score}";
        }

        public int CompareTo(object? obj)
        {
            if (obj is not TeamState other)
            {
                throw new ArgumentException("Object is not a TeamState");
            }

            var result = this.CompareOnScore(other);
            if (result == 0)
            {
                result = this.CompareOnGoalDifference(other);
            }
            if (result == 0)
            {
                result = this.CompareOnForGoals(other);
            }
            if (result == 0)
            {
                result = this.CompareOnMatchUpResult(other);
            }
            return result;
        }
    }
}
