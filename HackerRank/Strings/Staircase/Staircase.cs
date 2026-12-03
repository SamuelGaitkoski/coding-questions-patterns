namespace CodingPatterns.HackerRank.Strings.Staircase;

// HackerRank — Staircase
// Return a right-aligned staircase of n rows: row i has (n - i) spaces followed
// by i '#' characters.
public class Solution
{
    // Single approach: build each row from two runs of repeated characters.
    // new string(ch, count) allocates the row once instead of concatenating
    // character by character. O(n^2) characters of output — optimal, since the
    // output itself has n^2 characters. O(n^2) space for the result.
    public string[] Staircase(int n)
    {
        var rows = new string[n];
        for (int i = 1; i <= n; i++)
            rows[i - 1] = new string(' ', n - i) + new string('#', i);
        return rows;
    }
}
