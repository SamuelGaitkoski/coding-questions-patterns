namespace CodingPatterns.HackerRank.Math.ModifiedKaprekarNumbers;

using System.Collections.Generic;

// HackerRank — Modified Kaprekar Numbers
// n (with d digits) is a modified Kaprekar number if splitting n^2 into a right
// part of exactly d digits and a left part of the remaining digits (empty = 0)
// gives two numbers that sum to n. Return all such n in [p, q] (q <= 10^5);
// an empty result means "INVALID RANGE".
public class Solution
{
    // Basic: work with the decimal string of n^2 and cut it with Substring.
    // O((q - p) · d) time plus string allocations, O(d) space per number.
    public int[] KaprekarNumbersStrings(int p, int q)
    {
        var result = new List<int>();
        for (int n = p; n <= q; n++)
        {
            int d = n.ToString().Length;
            string square = ((long)n * n).ToString();

            string leftText = square.Substring(0, square.Length - d);
            string rightText = square.Substring(square.Length - d);
            long left = leftText.Length == 0 ? 0 : long.Parse(leftText);
            long right = long.Parse(rightText);

            if (left + right == n)
                result.Add(n);
        }
        return result.ToArray();
    }

    // Optimal: the same split with arithmetic — divide and mod by 10^d. No
    // strings, no parsing; 10^d is updated only when n gains a digit.
    // O(q - p) time, O(1) extra space (beyond the output).
    public int[] KaprekarNumbersArithmetic(int p, int q)
    {
        var result = new List<int>();
        long pow = 10;                               // 10^d for the current digit count
        while (pow <= p)
            pow *= 10;

        for (int n = p; n <= q; n++)
        {
            if (n == pow)
                pow *= 10;                           // n just gained a digit

            long square = (long)n * n;
            if (square / pow + square % pow == n)
                result.Add(n);
        }
        return result.ToArray();
    }
}
