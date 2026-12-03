namespace CodingPatterns.HackerRank.Matrix.QueensAttackII;

using System.Collections.Generic;

// HackerRank — Queen's Attack II
// An n x n board (rows/cols 1..n) holds one queen at (rQ, cQ) and some obstacles.
// The queen attacks along the 8 directions until the edge or the first obstacle.
// Return how many squares she attacks. (HackerRank also passes k = obstacle
// count, which is just obstacles.Length, so it is omitted here.)
public class Solution
{
    private static readonly (int Dr, int Dc)[] Directions =
    {
        (-1, -1), (-1, 0), (-1, 1),
        ( 0, -1),          ( 0, 1),
        ( 1, -1), ( 1, 0), ( 1, 1),
    };

    // Basic: put obstacles in a hash set and walk each of the 8 rays one square
    // at a time until the edge or an obstacle. O(n + k) time, O(k) space —
    // fine, but the walk costs O(n) even when the board is huge and empty.
    public int QueensAttackWalk(int n, int rQ, int cQ, int[][] obstacles)
    {
        var blocked = new HashSet<(int, int)>();
        foreach (int[] o in obstacles)
            blocked.Add((o[0], o[1]));

        int attacked = 0;
        foreach (var (dr, dc) in Directions)
        {
            int r = rQ + dr, c = cQ + dc;
            while (r >= 1 && r <= n && c >= 1 && c <= n && !blocked.Contains((r, c)))
            {
                attacked++;
                r += dr;
                c += dc;
            }
        }
        return attacked;
    }

    // Optimal: never walk. Start each ray at its distance to the board edge, then
    // let every obstacle that sits on a ray shorten that ray to (steps - 1).
    // O(k) time, O(1) space — independent of n.
    public int QueensAttackNearestObstacle(int n, int rQ, int cQ, int[][] obstacles)
    {
        // reach[d] = squares available along direction d.
        var reach = new int[Directions.Length];
        for (int d = 0; d < Directions.Length; d++)
        {
            var (dr, dc) = Directions[d];
            reach[d] = System.Math.Min(EdgeDistance(dr, rQ, n), EdgeDistance(dc, cQ, n));
        }

        foreach (int[] o in obstacles)
        {
            int dRow = o[0] - rQ, dCol = o[1] - cQ;

            // On a ray only if same row, same column, or same diagonal.
            if (dRow != 0 && dCol != 0 && System.Math.Abs(dRow) != System.Math.Abs(dCol))
                continue;

            int d = Array.IndexOf(Directions, (System.Math.Sign(dRow), System.Math.Sign(dCol)));
            int steps = System.Math.Max(System.Math.Abs(dRow), System.Math.Abs(dCol));
            reach[d] = System.Math.Min(reach[d], steps - 1);
        }

        int attacked = 0;
        foreach (int r in reach)
            attacked += r;
        return attacked;
    }

    // How far one coordinate can move in direction `step` (-1, 0, +1) before
    // leaving 1..n. A zero step never limits the ray.
    private static int EdgeDistance(int step, int pos, int n) =>
        step switch
        {
            1 => n - pos,
            -1 => pos - 1,
            _ => int.MaxValue,
        };
}
