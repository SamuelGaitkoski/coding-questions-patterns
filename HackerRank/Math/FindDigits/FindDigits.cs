namespace CodingPatterns.HackerRank.Math.FindDigits;

// HackerRank — Find Digits
// Count the digits of n that divide n evenly (zero digits never count; repeated
// digits count each time).
public class Solution
{
    // Single approach: peel digits off a copy with % 10 and / 10, testing each
    // against the original n. O(number of digits) = O(log n) time, O(1) space.
    // (A string-based version would work but adds allocations for no benefit.)
    public int FindDigits(int n)
    {
        int count = 0;
        for (int rest = n; rest > 0; rest /= 10)
        {
            int digit = rest % 10;
            if (digit != 0 && n % digit == 0)
                count++;
        }
        return count;
    }
}
