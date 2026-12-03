namespace CodingPatterns.HackerRank.Math.MiniMaxSum;

// HackerRank — Mini-Max Sum
// Given five positive integers (each up to 10^9), return the minimum and maximum
// sums obtainable by adding exactly four of them. (Works for any length >= 2:
// "all but one".)
public class Solution
{
    // Basic: sort, then the smallest four and the largest four are the answers.
    // O(n log n) time, O(n) space for the sorted copy.
    public long[] MiniMaxSumSort(int[] arr)
    {
        long[] sorted = arr.Select(x => (long)x).OrderBy(x => x).ToArray();
        int n = sorted.Length;

        long min = 0, max = 0;
        for (int i = 0; i < n - 1; i++)
        {
            min += sorted[i];                 // everything except the largest
            max += sorted[i + 1];             // everything except the smallest
        }
        return new[] { min, max };
    }

    // Optimal: "sum of all but one" = total - the one left out. Leaving out the
    // largest gives the minimum, leaving out the smallest gives the maximum.
    // One pass for total, min and max. O(n) time, O(1) space.
    public long[] MiniMaxSumOnePass(int[] arr)
    {
        long total = 0;
        int smallest = int.MaxValue, largest = int.MinValue;
        foreach (int x in arr)
        {
            total += x;
            smallest = System.Math.Min(smallest, x);
            largest = System.Math.Max(largest, x);
        }
        return new[] { total - largest, total - smallest };
    }
}
