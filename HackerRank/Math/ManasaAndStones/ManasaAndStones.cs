namespace CodingPatterns.HackerRank.Math.ManasaAndStones;

using System.Collections.Generic;

// HackerRank — Manasa and Stones
// A trail of n stones starts at 0; each next stone is either a or b more than
// the previous one. Return every possible value of the last stone, ascending.
public class Solution
{
    // Basic: track the set of reachable values stone by stone. The set never
    // grows past n distinct values, so this avoids the 2^(n-1) path explosion.
    // O(n^2) time (n steps × up to n values, plus hashing), O(n) space.
    public int[] StonesReachableSets(int n, int a, int b)
    {
        var values = new HashSet<int> { 0 };
        for (int step = 1; step < n; step++)
        {
            var next = new HashSet<int>();
            foreach (int v in values)
            {
                next.Add(v + a);
                next.Add(v + b);
            }
            values = next;
        }

        int[] result = values.ToArray();
        Array.Sort(result);
        return result;
    }

    // Optimal: order doesn't matter, only how many of the n - 1 steps use the
    // bigger difference. With i big steps the last stone is
    // i·max + (n - 1 - i)·min, which rises with i — so the answers come out
    // already sorted. If a == b there's just one value.
    // O(n) time, O(1) extra space.
    public int[] StonesCountBigSteps(int n, int a, int b)
    {
        if (a == b)
            return new[] { (n - 1) * a };

        int small = System.Math.Min(a, b), big = System.Math.Max(a, b);
        var result = new int[n];
        for (int i = 0; i < n; i++)
            result[i] = i * big + (n - 1 - i) * small;
        return result;
    }
}
