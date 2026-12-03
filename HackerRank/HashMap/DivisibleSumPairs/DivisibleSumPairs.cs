namespace CodingPatterns.HackerRank.HashMap.DivisibleSumPairs;

// HackerRank — Divisible Sum Pairs
// Count pairs (i < j) with (ar[i] + ar[j]) divisible by k.
// Secondary pattern: Math (remainders).
public class Solution
{
    // Basic: check every pair. O(n^2) time, O(1) space.
    public int DivisibleSumPairsBruteForce(int k, int[] ar)
    {
        int pairs = 0;
        for (int i = 0; i < ar.Length; i++)
            for (int j = i + 1; j < ar.Length; j++)
                if ((ar[i] + ar[j]) % k == 0)
                    pairs++;
        return pairs;
    }

    // Optimal: the Two Sum idea with remainders. A pair works iff the
    // remainders add up to 0 mod k, so for each number, its partners are all
    // earlier numbers with remainder (k - r) % k. Count remainders seen so far.
    // O(n + k) time, O(k) space.
    public int DivisibleSumPairsRemainders(int k, int[] ar)
    {
        var seen = new int[k];
        int pairs = 0;
        foreach (int x in ar)
        {
            int r = x % k;
            pairs += seen[(k - r) % k];          // check before insert: no self-pairs
            seen[r]++;
        }
        return pairs;
    }
}
