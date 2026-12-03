namespace CodingPatterns.HackerRank.Math.AbsolutePermutation;

// HackerRank — Absolute Permutation
// Find the lexicographically smallest permutation P of 1..n with
// |P[i] - i| == k for every position i (1-indexed). Return [-1] if none exists.
// Secondary pattern: Greedy.
public class Solution
{
    // Basic: greedy, position by position, always taking the smaller candidate
    // i - k if it is still unused, otherwise i + k. If neither is available, there
    // is no answer. Why taking i - k is safe: value i - k can only go at positions
    // i - 2k or i; i - 2k already passed it over, so if i doesn't take it, nobody can.
    // O(n) time, O(n) space for the "used" flags.
    public int[] AbsolutePermutationGreedy(int n, int k)
    {
        var result = new int[n];
        var used = new bool[n + 1];

        for (int i = 1; i <= n; i++)
        {
            if (i - k >= 1 && !used[i - k])
                result[i - 1] = i - k;
            else if (i + k <= n && !used[i + k])
                result[i - 1] = i + k;
            else
                return new[] { -1 };

            used[result[i - 1]] = true;
        }
        return result;
    }

    // Optimal: the greedy always produces the same shape — blocks of k positions
    // that alternately add k and subtract k: (+k ×k, -k ×k, +k ×k, ...). That
    // only closes up if n splits into whole pairs of blocks, i.e. n % 2k == 0.
    // So answer feasibility in O(1), then write the pattern with no bookkeeping.
    // O(n) time (output), O(1) extra space.
    public int[] AbsolutePermutationFormula(int n, int k)
    {
        if (k == 0)
            return Enumerable.Range(1, n).ToArray();      // the identity
        if (n % (2 * k) != 0)
            return new[] { -1 };

        var result = new int[n];
        for (int i = 1; i <= n; i++)
        {
            // Block number (i - 1) / k: even blocks shift up, odd blocks shift down.
            bool shiftUp = (i - 1) / k % 2 == 0;
            result[i - 1] = shiftUp ? i + k : i - k;
        }
        return result;
    }
}
