using MiniSimulator.BusinessLogic.Models;

namespace MiniSimulator.Console.UIModels
{
    /// <summary>
    /// This class is honestly horrible, I apologize.
    /// I wanted to quickly create a nice console table output for the game state, but did not want to waste time with fixing the layout.
    /// I asked Co-pilot to help me generate this code quickly. I think it's a good example of the strength and weakness of AI in coding.
    /// If I had more time I would refactor this into something readable.
    /// </summary>
    public class GameState(IList<TeamState> teams)
    {
        public IList<TeamState> Teams { get; private set; } = teams;

        public override string ToString()
        {
            var headers = new[] { "Pos", "Team", "Played", "Win", "Draw", "Loss", "For", "Against", "+/-", "Points" };

            var rows = new List<string[]> { headers };
            for (int i = 0; i < teams.Count; i++)
            {
                var t = teams[i];
                var pos = (i + 1).ToString();
                if (i < 2) pos = "* " + pos; // mark first two positions
                rows.Add(new[]
                {
                    pos,
                    t.Team.Name,
                    t.Played.ToString(),
                    t.Wins.ToString(),
                    t.Draws.ToString(),
                    t.Losses.ToString(),
                    t.For.ToString(),
                    t.Against.ToString(),
                    (t.For - t.Against).ToString(),
                    t.Score.ToString()
                });
            }

            var colWidths = new int[headers.Length];
            for (int c = 0; c < headers.Length; c++)
                colWidths[c] = rows.Max(r => r[c].Length);

            var leftAlignedIndex = 1;
            var sb = new System.Text.StringBuilder();
            for (int r = 0; r < rows.Count; r++)
            {
                var row = rows[r];
                for (int c = 0; c < row.Length; c++)
                {
                    bool leftAlign = c == leftAlignedIndex;
                    string cell = leftAlign
                        ? row[c].PadRight(colWidths[c])
                        : row[c].PadLeft(colWidths[c]);

                    sb.Append(cell);
                    if (c < row.Length - 1)
                        sb.Append("  ");
                }
                if (r == 0)
                {
                    sb.AppendLine();
                    for (int c = 0; c < colWidths.Length; c++)
                    {
                        sb.Append(new string('-', colWidths[c]));
                        if (c < colWidths.Length - 1) sb.Append("  ");
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString().TrimEnd();
        }
    }
}
