using MiniSimulator.BusinessLogic.Matches;
using MiniSimulator.BusinessLogic.Models;
using MiniSimulator.BusinessLogic.Teams;

namespace MiniSimulator.BusinessLogic
{
    /// <summary>
    /// This class is the main interface for a front end to simulate a tournament with several teams.
    /// It's mostly responsible for orchestrating the different components that run the simulation and keeping track of current round.
    /// </summary>
    public class Simulator(IMatchupGenerator matchupGenerator,
                           ITeamRepository teamRepository,
                           IMatchResultGenerator matchResultGenerator,
                           IMatchResultProcessor matchResultProcessor) : ISimulator
    {
        private IList<Matchup> matchups = [];
        private int currentRound = 0;

        public int InitializeSimulation()
        {
            teamRepository.Clear();
            var teams = teamRepository.GetTeams();
            this.matchups = matchupGenerator.GenerateMatchups(teams);
            this.currentRound = 1;

            return matchups.Max(m => m.RoundNumber);
        }

        public IList<MatchupResult> PlayRound()
        {
            var currentMatchups = this.matchups.Where(m => m.RoundNumber == this.currentRound).ToList();
            var result = matchResultGenerator.GenerateResults(currentMatchups);
            matchResultProcessor.ProcessResults(result);

            this.currentRound += 1;

            return result;
        }

        public IList<TeamState> GetCurrentTeamStates()
        {
            var teamStates = teamRepository.GetTeamStates();
            var rankedTeamStates = teamStates.OrderByDescending(team => team).ToList();

            return rankedTeamStates;
        }
    }
}
