namespace CodingPatterns.HackerRank.HashMap.MinimumDistances;

using System.Collections.Generic;

// HackerRank — Minimum Distances
// Return the smallest |i - j| over pairs with a[i] == a[j], or -1 if no value
// repeats.
public class Solution
{
    // Basic: compare every pair. O(n^2) time, O(1) space.
    public int MinimumDistancesBruteForce(int[] a)
    {
        int best = int.MaxValue;
        for (int i = 0; i < a.Length; i++)
            for (int j = i + 1; j < a.Length; j++)
                if (a[i] == a[j])
                    best = System.Math.Min(best, j - i);
        return best == int.MaxValue ? -1 : best;
    }

    // Optimal: the closest partner of a[j] to its left is the most recent
    // occurrence of that value. Remember the last index of each value as we go.
    // O(n) time, O(distinct values) space.
    public int MinimumDistancesLastSeen(int[] a)
    {
        var lastSeen = new Dictionary<int, int>();
        int best = int.MaxValue;

        for (int j = 0; j < a.Length; j++)
        {
            if (lastSeen.TryGetValue(a[j], out int i))
                best = System.Math.Min(best, j - i);
            lastSeen[a[j]] = j;                   // overwrite: only the latest matters
        }
        return best == int.MaxValue ? -1 : best;
    }
}
