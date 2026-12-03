namespace CodingPatterns.HackerRank.Simulation.ViralAdvertising;

// HackerRank — Viral Advertising
// Day 1: an ad is shared with 5 people. Each day, floor(shared / 2) people like
// it, and each of them shares it with 3 new people the next day. Return the
// cumulative number of likes after n days.
public class Solution
{
    // Single approach: simulate day by day. The floor() each day breaks the
    // geometric pattern, so there's no clean closed form — but n <= 50, and the
    // loop is O(n) time, O(1) space.
    public int ViralAdvertising(int n)
    {
        int shared = 5, cumulative = 0;
        for (int day = 1; day <= n; day++)
        {
            int liked = shared / 2;
            cumulative += liked;
            shared = liked * 3;
        }
        return cumulative;
    }
}
