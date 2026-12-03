namespace CodingPatterns.HackerRank.Matrix.CavityMap;

// HackerRank — Cavity Map
// A square grid of depth digits. A cell is a cavity if it's not on the border
// and its depth is strictly greater than each of its four edge-adjacent
// neighbours. Return the grid with every cavity replaced by 'X'.
public class Solution
{
    // Basic: mark cavities in place, row by row. This is only safe because a
    // cavity's neighbours can never be cavities themselves (each is strictly
    // shallower than it), so an 'X' is never compared against. Still, it relies
    // on that argument, and on 'X' sorting above '9' if it ever were compared.
    // O(n^2) time, O(n^2) space for the mutable copy.
    public string[] CavityMapInPlace(string[] grid)
    {
        int n = grid.Length;
        char[][] cells = grid.Select(row => row.ToCharArray()).ToArray();

        for (int r = 1; r < n - 1; r++)
            for (int c = 1; c < n - 1; c++)
            {
                char d = cells[r][c];
                if (d > cells[r - 1][c] && d > cells[r + 1][c] && d > cells[r][c - 1] && d > cells[r][c + 1])
                    cells[r][c] = 'X';
            }

        return cells.Select(row => new string(row)).ToArray();
    }

    // Better: read only from the original grid and write into a separate copy.
    // Every comparison sees original digits, so correctness doesn't depend on
    // the "neighbours of a cavity aren't cavities" argument or on the char code
    // of 'X'. Same O(n^2) time, O(n^2) space.
    public string[] CavityMapReadOnly(string[] grid)
    {
        int n = grid.Length;
        var result = new string[n];

        for (int r = 0; r < n; r++)
        {
            if (r == 0 || r == n - 1)
            {
                result[r] = grid[r];                 // border rows never change
                continue;
            }

            char[] row = grid[r].ToCharArray();
            for (int c = 1; c < n - 1; c++)
            {
                char d = grid[r][c];
                if (d > grid[r - 1][c] && d > grid[r + 1][c] && d > grid[r][c - 1] && d > grid[r][c + 1])
                    row[c] = 'X';
            }
            result[r] = new string(row);
        }
        return result;
    }
}
