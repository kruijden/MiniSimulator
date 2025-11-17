using MiniSimulator.BusinessLogic.Models;
using MiniSimulator.BusinessLogic.Teams;

namespace MiniSimulator.Storage
{
    /// <summary>
    /// A simple in-memory implementation of the ITeamRepository interface.
    /// </summary>
    public class MemoryTeamRepository() : ITeamRepository
    {
        private readonly IList<Team> teams =
        [
            new Team("Ado", 25, 25, 80),
            new Team("Ajax", 75, 25, 0),
            new Team("Heerenveen", 50, 50, -50),
            new Team("PSV", 80, 80, -20)
        ];
        private readonly Dictionary<string, TeamState> teamStates = new();

        public IList<Team> GetTeams()
        {
            return teams;
        }

        public void StoreTeamState(TeamState teamState)
        {
            if (teamStates.TryAdd(teamState.Team.Name, teamState))
            {
                return;
            }
            teamStates[teamState.Team.Name] = teamState;
        }

        public TeamState GetTeamState(Team team)
        {
            if (teamStates.TryGetValue(team.Name, out var teamState))
            {
                return teamState;
            }
            return new(team);
        }

        public IList<TeamState> GetTeamStates()
        {
            return [.. teamStates.Values];
        }

        public void Clear()
        {
            teamStates.Clear();
        }
    }
}
