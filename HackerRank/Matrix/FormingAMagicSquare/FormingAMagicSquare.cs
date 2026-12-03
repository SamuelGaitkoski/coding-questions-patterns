namespace CodingPatterns.HackerRank.Matrix.FormingAMagicSquare;

// HackerRank — Forming a Magic Square
// Given a 3x3 grid of digits 1..9, change cells so it becomes a magic square
// (distinct values 1..9, every row, column and diagonal summing to 15).
// Changing a value a to b costs |a - b|. Return the minimum total cost.
// Secondary pattern: Math (the structure of 3x3 magic squares).
public class Solution
{
    // Basic: try every arrangement of 1..9, keep the ones that are magic and
    // take the cheapest. 9! = 362,880 candidates, each checked in O(1) — slow-ish
    // but needs no insight at all. O(9! · 9) time, O(9) space.
    public int FormingMagicSquareBruteForce(int[][] s)
    {
        int best = int.MaxValue;
        var grid = new int[9];
        var used = new bool[10];

        Permute(0);
        return best;

        void Permute(int pos)
        {
            if (pos == 9)
            {
                if (IsMagic(grid))
                    best = Math.Min(best, Cost(s, grid));
                return;
            }

            for (int digit = 1; digit <= 9; digit++)
            {
                if (used[digit])
                    continue;
                used[digit] = true;
                grid[pos] = digit;
                Permute(pos + 1);
                used[digit] = false;
            }
        }
    }

    // Optimal: there are exactly 8 magic squares of order 3 — the Lo Shu square
    // and its 4 rotations × 2 mirror images. Generate them from one seed and take
    // the cheapest. O(8 · 9) = O(1) time, O(1) space.
    public int FormingMagicSquareLoShu(int[][] s)
    {
        // Row-major 3x3. 5 must sit in the centre, evens in the corners.
        int[] square = { 8, 1, 6, 3, 5, 7, 4, 9, 2 };
        int best = int.MaxValue;

        for (int mirror = 0; mirror < 2; mirror++)
        {
            for (int turn = 0; turn < 4; turn++)
            {
                best = Math.Min(best, Cost(s, square));
                square = Rotate(square);
            }
            square = Mirror(square);
        }
        return best;
    }

    private static int Cost(int[][] s, int[] square)
    {
        int cost = 0;
        for (int i = 0; i < 9; i++)
            cost += Math.Abs(s[i / 3][i % 3] - square[i]);
        return cost;
    }

    private static bool IsMagic(int[] g)
    {
        for (int i = 0; i < 3; i++)
        {
            if (g[i * 3] + g[i * 3 + 1] + g[i * 3 + 2] != 15) return false; // row i
            if (g[i] + g[i + 3] + g[i + 6] != 15) return false;             // column i
        }
        return g[0] + g[4] + g[8] == 15 && g[2] + g[4] + g[6] == 15;
    }

    // 90° clockwise: new[r][c] = old[2 - c][r].
    private static int[] Rotate(int[] sq)
    {
        var rotated = new int[9];
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 3; c++)
                rotated[r * 3 + c] = sq[(2 - c) * 3 + r];
        return rotated;
    }

    // Left–right mirror: new[r][c] = old[r][2 - c].
    private static int[] Mirror(int[] sq)
    {
        var mirrored = new int[9];
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 3; c++)
                mirrored[r * 3 + c] = sq[r * 3 + (2 - c)];
        return mirrored;
    }
}
