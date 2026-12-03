namespace CodingPatterns.HackerRank.RangeQuery.ServiceLane;

// HackerRank — Service Lane
// width[k] is the lane width at segment k. Each query [i, j] asks for the widest
// vehicle that can drive from i to j — the minimum width on that stretch.
// Return one answer per query.
public class Solution
{
    // Basic: scan the stretch for every query. O(q · n) time, O(1) extra space.
    public int[] ServiceLaneScan(int[] width, int[][] cases)
    {
        var result = new int[cases.Length];
        for (int c = 0; c < cases.Length; c++)
        {
            int min = int.MaxValue;
            for (int k = cases[c][0]; k <= cases[c][1]; k++)
                min = System.Math.Min(min, width[k]);
            result[c] = min;
        }
        return result;
    }

    // Optimal: sparse table for range-minimum queries.
    //   table[p][k] = min of width[k .. k + 2^p - 1]   (built by doubling)
    // Any range [i, j] is covered by two (possibly overlapping) blocks of size
    // 2^p, where 2^p is the largest power of two <= its length. Overlap is fine
    // because min is idempotent: min(x, x) = x.
    // O(n log n) build, O(1) per query, O(n log n) space.
    public int[] ServiceLaneSparseTable(int[] width, int[][] cases)
    {
        int n = width.Length;

        var log = new int[n + 1];                         // log[len] = floor(log2 len)
        for (int len = 2; len <= n; len++)
            log[len] = log[len / 2] + 1;

        var table = new int[log[n] + 1][];
        table[0] = (int[])width.Clone();
        for (int p = 1; p < table.Length; p++)
        {
            int half = 1 << (p - 1);
            table[p] = new int[n - (1 << p) + 1];
            for (int k = 0; k < table[p].Length; k++)
                table[p][k] = System.Math.Min(table[p - 1][k], table[p - 1][k + half]);
        }

        var result = new int[cases.Length];
        for (int c = 0; c < cases.Length; c++)
        {
            int i = cases[c][0], j = cases[c][1];
            int p = log[j - i + 1];
            result[c] = System.Math.Min(table[p][i], table[p][j - (1 << p) + 1]);
        }
        return result;
    }
}
