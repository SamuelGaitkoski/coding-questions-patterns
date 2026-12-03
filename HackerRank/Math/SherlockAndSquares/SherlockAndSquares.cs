namespace CodingPatterns.HackerRank.Math.SherlockAndSquares;

// HackerRank — Sherlock and Squares
// Count the perfect squares in the inclusive range [a, b] (1 <= a <= b <= 10^9).
public class Solution
{
    // Basic: check every number in the range for being a perfect square.
    // O(b - a) time, O(1) space — up to 10^9 checks per query.
    public int SquaresBruteForce(int a, int b)
    {
        int count = 0;
        for (long x = a; x <= b; x++)
        {
            long root = IntSqrt(x);
            if (root * root == x)
                count++;
        }
        return count;
    }

    // Optimal: the squares in [a, b] are k^2 for k from ceil(sqrt a) to
    // floor(sqrt b), so just count that range of roots. O(1) time, O(1) space.
    public int SquaresByRoots(int a, int b)
    {
        long high = IntSqrt(b);                    // floor(sqrt b)
        long low = IntSqrt(a);
        if (low * low < a)
            low++;                                 // ceil(sqrt a)
        return (int)System.Math.Max(0, high - low + 1);
    }

    // floor(sqrt x) without trusting floating point at the boundaries.
    private static long IntSqrt(long x)
    {
        long r = (long)System.Math.Sqrt(x);
        while (r * r > x) r--;
        while ((r + 1) * (r + 1) <= x) r++;
        return r;
    }
}
