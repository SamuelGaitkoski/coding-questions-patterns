namespace CodingPatterns.HackerRank.Math.NumberLineJumps;

// HackerRank — Number Line Jumps (a.k.a. Kangaroo)
// Two kangaroos start at x1 < x2 and jump v1 and v2 per step, simultaneously.
// Return "YES" if they ever land on the same spot at the same time, else "NO".
public class Solution
{
    // Basic: simulate. If the back kangaroo is ever ahead, they've passed each
    // other without meeting. HackerRank bounds positions and speeds by 10^4, so
    // 10^4 steps is enough to decide. O(10^4) time, O(1) space.
    public string KangarooSimulate(int x1, int v1, int x2, int v2)
    {
        long a = x1, b = x2;
        for (int step = 0; step <= 10_000; step++)
        {
            if (a == b) return "YES";
            if (a > b) return "NO";            // overtook without landing together
            a += v1;
            b += v2;
        }
        return "NO";
    }

    // Optimal: they meet after t >= 0 jumps iff x1 + t·v1 = x2 + t·v2, i.e.
    // t = (x2 - x1) / (v1 - v2). The back kangaroo must be faster (v1 > v2), and
    // t must be a whole number. O(1) time, O(1) space.
    public string KangarooFormula(int x1, int v1, int x2, int v2)
    {
        if (x1 == x2) return "YES";
        if (v1 <= v2) return "NO";             // never closes the gap
        return (x2 - x1) % (v1 - v2) == 0 ? "YES" : "NO";
    }
}
