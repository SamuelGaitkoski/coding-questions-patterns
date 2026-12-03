namespace CodingPatterns.HackerRank.Sorting.BigSorting;

using System.Numerics;

// HackerRank — Big Sorting
// unsorted holds positive integers as strings, up to 10^6 digits each (no
// leading zeros). Return them sorted in non-decreasing numeric order.
public class Solution
{
    // Basic: parse every string into a BigInteger and sort numerically.
    // Parsing a d-digit number is super-linear in d, and every comparison works
    // on big numbers. O(total digits · parse cost + n log n · compare) time,
    // O(total digits) space for the parsed values.
    public string[] BigSortingParse(string[] unsorted) =>
        unsorted.OrderBy(BigInteger.Parse).ToArray();

    // Optimal: never parse. Without leading zeros, a shorter string is a smaller
    // number; equal-length strings compare digit by digit, which is exactly
    // ordinal string comparison. O(n log n) comparisons, each O(1) when lengths
    // differ and O(d) only on a length tie. No extra numeric storage.
    public string[] BigSortingByLength(string[] unsorted)
    {
        string[] result = (string[])unsorted.Clone();
        Array.Sort(result, (a, b) =>
            a.Length != b.Length ? a.Length.CompareTo(b.Length) : string.CompareOrdinal(a, b));
        return result;
    }
}
