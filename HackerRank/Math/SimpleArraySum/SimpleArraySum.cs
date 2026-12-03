namespace CodingPatterns.HackerRank.Math.SimpleArraySum;

// HackerRank — Simple Array Sum
// Return the sum of the array's elements (values up to 1000, n up to 1000).
public class Solution
{
    // Single approach: one pass with an accumulator. Every element must be read,
    // so O(n) is a lower bound — LINQ's Sum() would be equivalent.
    // O(n) time, O(1) space.
    public int SimpleArraySum(int[] ar)
    {
        int sum = 0;
        foreach (int x in ar)
            sum += x;
        return sum;
    }
}
