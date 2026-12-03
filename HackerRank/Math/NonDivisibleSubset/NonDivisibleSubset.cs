namespace CodingPatterns.HackerRank.Math.NonDivisibleSubset;

// HackerRank — Non-Divisible Subset
// Return the size of the largest subset of `s` in which no two elements sum
// to a multiple of k.
// Secondary pattern: HashMap / counting (remainder buckets), Greedy.
public class Solution
{
    // Basic: try every subset (bitmask) and check every pair inside it.
    // Only usable for small inputs. O(2^n · n^2) time, O(1) extra space.
    public int NonDivisibleSubsetBruteForce(int k, int[] s)
    {
        int n = s.Length;
        int best = 0;

        for (int mask = 1; mask < (1 << n); mask++)
        {
            int size = System.Numerics.BitOperations.PopCount((uint)mask);
            if (size <= best || !IsValid(mask))
                continue;
            best = size;
        }
        return best;

        bool IsValid(int mask)
        {
            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) == 0) continue;
                for (int j = i + 1; j < n; j++)
                {
                    if ((mask & (1 << j)) != 0 && (s[i] + s[j]) % k == 0)
                        return false;
                }
            }
            return true;
        }
    }

    // Optimal: only remainders mod k matter. Two numbers clash exactly when their
    // remainders are r and k - r. So bucket by remainder and, for each pair of
    // complementary buckets, keep the bigger one whole. Remainder 0 (and k/2 when
    // k is even) clashes with itself, so at most one element from it.
    // O(n + k) time, O(k) space.
    public int NonDivisibleSubsetRemainders(int k, int[] s)
    {
        var count = new int[k];
        foreach (int x in s)
            count[x % k]++;

        int size = System.Math.Min(count[0], 1);              // multiples of k

        for (int r = 1; r <= k / 2; r++)
        {
            if (r == k - r)
                size += System.Math.Min(count[r], 1);         // k even, r = k/2
            else
                size += System.Math.Max(count[r], count[k - r]);
        }
        return size;
    }
}
