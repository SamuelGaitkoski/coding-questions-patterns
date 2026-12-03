namespace CodingPatterns.HackerRank.HashMap.EqualizeTheArray;

using System.Collections.Generic;

// HackerRank — Equalize the Array
// Return the minimum number of deletions so that all remaining elements are equal.
public class Solution
{
    // Keep the most frequent value, delete everything else: n - maxFrequency.
    // Both approaches just differ in how they find maxFrequency.

    // Basic: sort so equal values are adjacent, then find the longest run.
    // O(n log n) time, O(n) space for the sorted copy.
    public int EqualizeArraySort(int[] arr)
    {
        int[] sorted = (int[])arr.Clone();
        Array.Sort(sorted);

        int longest = 0, run = 0;
        for (int i = 0; i < sorted.Length; i++)
        {
            run = i > 0 && sorted[i] == sorted[i - 1] ? run + 1 : 1;
            longest = System.Math.Max(longest, run);
        }
        return arr.Length - longest;
    }

    // Optimal: count occurrences in a dictionary in one pass.
    // O(n) time, O(distinct values) space.
    public int EqualizeArrayCount(int[] arr)
    {
        var count = new Dictionary<int, int>();
        int maxFrequency = 0;
        foreach (int x in arr)
        {
            int c = count.GetValueOrDefault(x) + 1;
            count[x] = c;
            maxFrequency = System.Math.Max(maxFrequency, c);
        }
        return arr.Length - maxFrequency;
    }
}
