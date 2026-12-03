namespace CodingPatterns.HackerRank.Matrix.TheBombermanGame;

// HackerRank — The Bomberman Game
// Grid of '.' (empty) and 'O' (bomb). Second 0: initial bombs are planted.
// Second 1: nothing happens. From then on, alternately: plant bombs in every
// empty cell (even seconds), and detonate every bomb planted 3 seconds earlier
// (odd seconds). A detonation clears the bomb's cell and its 4 neighbours (no
// chain reaction). Return the grid after n seconds (n up to 10^9).
// Secondary pattern: Math (cycle detection).
public class Solution
{
    // Basic: simulate second by second, remembering when each bomb was planted.
    // Correct for any n, but O(n · R · C) time — hopeless for n = 10^9.
    // O(R · C) space.
    public string[] BomberManSimulate(int n, string[] grid)
    {
        int R = grid.Length, C = grid[0].Length;
        var plantedAt = new int[R, C];               // -1 = empty
        for (int r = 0; r < R; r++)
            for (int c = 0; c < C; c++)
                plantedAt[r, c] = grid[r][c] == 'O' ? 0 : -1;

        for (int t = 2; t <= n; t++)
        {
            if (t % 2 == 0)
            {
                // Plant everywhere empty.
                for (int r = 0; r < R; r++)
                    for (int c = 0; c < C; c++)
                        if (plantedAt[r, c] == -1)
                            plantedAt[r, c] = t;
            }
            else
            {
                // Collect first, then clear — so a bomb destroyed by a neighbour
                // at the same second still explodes (both were due anyway).
                var due = new List<(int, int)>();
                for (int r = 0; r < R; r++)
                    for (int c = 0; c < C; c++)
                        if (plantedAt[r, c] == t - 3)
                            due.Add((r, c));

                foreach (var (r, c) in due)
                    foreach (var (nr, nc) in BlastArea(r, c))
                        if (nr >= 0 && nr < R && nc >= 0 && nc < C)
                            plantedAt[nr, nc] = -1;
            }
        }

        var result = new string[R];
        for (int r = 0; r < R; r++)
        {
            var row = new char[C];
            for (int c = 0; c < C; c++)
                row[c] = plantedAt[r, c] == -1 ? '.' : 'O';
            result[r] = new string(row);
        }
        return result;
    }

    // Optimal: the states repeat with period 4 after second 1.
    //   n == 1          -> the initial grid
    //   n even          -> every cell holds a bomb
    //   n % 4 == 3      -> the initial bombs went off over a full grid
    //   n % 4 == 1 (>1) -> the survivors of that blast went off over a full grid
    // So at most two detonations are ever computed. O(R · C) time and space.
    public string[] BomberManCycle(int n, string[] grid)
    {
        if (n == 1)
            return grid;
        if (n % 2 == 0)
            return grid.Select(row => new string('O', row.Length)).ToArray();

        string[] firstBlast = Detonate(grid);        // state at t = 3, 7, 11, ...
        return n % 4 == 3 ? firstBlast : Detonate(firstBlast); // t = 5, 9, 13, ...
    }

    // A full grid of bombs where every bomb in `bombs` explodes: the result is
    // 'O' everywhere except the exploded cells and their neighbours.
    private static string[] Detonate(string[] bombs)
    {
        int R = bombs.Length, C = bombs[0].Length;
        var result = new char[R][];
        for (int r = 0; r < R; r++)
            result[r] = Enumerable.Repeat('O', C).ToArray();

        for (int r = 0; r < R; r++)
            for (int c = 0; c < C; c++)
                if (bombs[r][c] == 'O')
                    foreach (var (nr, nc) in BlastArea(r, c))
                        if (nr >= 0 && nr < R && nc >= 0 && nc < C)
                            result[nr][nc] = '.';

        return result.Select(row => new string(row)).ToArray();
    }

    private static IEnumerable<(int, int)> BlastArea(int r, int c)
    {
        yield return (r, c);
        yield return (r - 1, c);
        yield return (r + 1, c);
        yield return (r, c - 1);
        yield return (r, c + 1);
    }
}
