namespace CodingPatterns.HackerRank.Math.AVeryBigSum;

// HackerRank — A Very Big Sum
// Return the sum of up to 10 integers, each up to 10^10 — too large for int.
public class Solution
{
    // Single approach: the same accumulator as Simple Array Sum, but in a 64-bit
    // long. The lesson is the data type, not the algorithm.
    // O(n) time, O(1) space.
    public long AVeryBigSum(long[] ar)
    {
        long sum = 0;
        foreach (long x in ar)
            sum += x;
        return sum;
    }
}
