using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.Matches
{
    /// <summary>
    /// Responsible for generating matchups between teams.
    /// Based on the assignment, each team should play against each other team once.
    /// The rules for deciding who plays home and away are unclear, but based on the information in the example:
    /// - Each team should have at least one home game.
    /// - Each team should have at least one away game.
    /// - The number of home and away games should be as balanced as possible.
    /// </summary>
    public class BasicMatchupGenerator : IMatchupGenerator
    {
        private readonly IList<Matchup> matchups = [];

        public IList<Matchup> GenerateMatchups(IList<Team> teams)
        {
            this.matchups.Clear();

            for (int i = 0; i < teams.Count; i += 1)
            {
                if (i + 1 >= teams.Count)
                    break;

                for (int j = i + 1; j < teams.Count; j += 1)
                {
                    Matchup matchup = this.GetMatchup(teams[i], teams[j]);

                    this.matchups.Add(matchup);
                }
            }

            this.AssignRoundNumbers();

            return this.matchups;
        }

        private Matchup GetMatchup(Team team, Team otherTeam)
        {
            Matchup matchup;
            if (ShouldPlayHome(team, otherTeam))
            {
                matchup = new Matchup(team, otherTeam, 0);
            }
            else
            {
                matchup = new Matchup(otherTeam, team, 0);
            }

            return matchup;
        }

        private void AssignRoundNumbers()
        {
            for (int roundNumber = 1; roundNumber <= this.matchups.Count; roundNumber += 1)
            {
                foreach (var matchup in this.matchups)
                {
                    if (matchup.RoundNumber != 0)
                        continue;
                    if (HasNotPlayedThisRound(matchup.HomeTeam, roundNumber) && HasNotPlayedThisRound(matchup.AwayTeam, roundNumber))
                    {
                        matchup.RoundNumber = roundNumber;
                    }
                }
            }
        }

        private bool HasNotPlayedThisRound(Team team, int roundNumber)
        {
            var hasPlayedThisRound = this.matchups.Any(m => m.RoundNumber == roundNumber && (m.HomeTeam == team || m.AwayTeam == team));
            return !hasPlayedThisRound;
        }

        private bool ShouldPlayHome(Team team, Team OtherTeam)
        {
            var hasNoHomeGameYet = this.matchups.Count(m => m.HomeTeam == team) == 0;
            var otherTeamHasNoHomeGameYet = this.matchups.Count(m => m.HomeTeam == OtherTeam) == 0;
            var hasMoreAwayGames = this.matchups.Count(m => m.HomeTeam == team) < this.matchups.Count(m => m.AwayTeam == team);
            var result = hasNoHomeGameYet || !otherTeamHasNoHomeGameYet || hasMoreAwayGames;
            return result;
        }
    }
}
