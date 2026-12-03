namespace CodingPatterns.HackerRank.Math.BetweenTwoSets;

// HackerRank — Between Two Sets
// Count the integers x such that every element of `a` divides x, and x divides
// every element of `b`.
public class Solution
{
    // Basic: x must lie between max(a) and min(b), so test every candidate in that
    // range against both arrays. O((min(b) - max(a)) · (n + m)) time, O(1) space.
    public int GetTotalXBruteForce(int[] a, int[] b)
    {
        int count = 0;
        for (int x = a.Max(); x <= b.Min(); x++)
        {
            if (a.All(v => x % v == 0) && b.All(v => v % x == 0))
                count++;
        }
        return count;
    }

    // Optimal: "every a divides x" means lcm(a) divides x; "x divides every b"
    // means x divides gcd(b). So the answers are exactly the multiples of L that
    // divide G — i.e. x = L · d where d is a divisor of G / L. Count those
    // divisors by trial division up to sqrt.
    // O((n + m) · log V + sqrt(G / L)) time, O(1) space.
    public int GetTotalXGcdLcm(int[] a, int[] b)
    {
        long lcm = 1;
        foreach (int v in a)
        {
            lcm = lcm / Gcd(lcm, v) * v;          // divide first to keep it small
            if (lcm > b.Min())
                return 0;                         // already too big to divide any b
        }

        long gcd = 0;
        foreach (int v in b)
            gcd = Gcd(gcd, v);

        if (gcd % lcm != 0)
            return 0;

        long q = gcd / lcm;
        int divisors = 0;
        for (long d = 1; d * d <= q; d++)
        {
            if (q % d == 0)
                divisors += d * d == q ? 1 : 2;   // d and q/d, once if they coincide
        }
        return divisors;
    }

    private static long Gcd(long x, long y)
    {
        while (y != 0)
            (x, y) = (y, x % y);
        return x;
    }
}
