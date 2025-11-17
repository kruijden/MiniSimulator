using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.BusinessLogic.Matches
{
    /// <summary>
    /// Generic interface for generating matchups between teams.
    /// Currently only a basic implementation is provided.
    /// </summary>
    public interface IMatchupGenerator
    {
        IList<Matchup> GenerateMatchups(IList<Team> teams);
    }
}