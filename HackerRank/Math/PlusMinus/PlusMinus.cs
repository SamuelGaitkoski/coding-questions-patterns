namespace CodingPatterns.HackerRank.Math.PlusMinus;

using System.Globalization;

// HackerRank — Plus Minus
// Return the fractions of positive, negative and zero elements, each formatted
// with exactly 6 decimal places.
public class Solution
{
    // Single approach: one counting pass, then three divisions. Every element has
    // to be classified, so O(n) is optimal. O(n) time, O(1) space.
    public string[] PlusMinus(int[] arr)
    {
        int positive = 0, negative = 0, zero = 0;
        foreach (int x in arr)
        {
            if (x > 0) positive++;
            else if (x < 0) negative++;
            else zero++;
        }

        // Divide as double, and format with the invariant culture so the decimal
        // separator is always '.', whatever the machine's locale.
        double n = arr.Length;
        return new[] { positive / n, negative / n, zero / n }
            .Select(f => f.ToString("F6", CultureInfo.InvariantCulture))
            .ToArray();
    }
}
