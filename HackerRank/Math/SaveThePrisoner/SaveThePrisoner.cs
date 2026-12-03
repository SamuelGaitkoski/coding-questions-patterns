namespace CodingPatterns.HackerRank.Math.SaveThePrisoner;

// HackerRank — Save the Prisoner!
// n prisoners sit in a circle (ids 1..n). m sweets are handed out one per
// prisoner, starting at chair s and going round in order. The last sweet is
// poisoned; return the id of the prisoner who receives it.
public class Solution
{
    // Basic: hand the sweets out one by one, wrapping from n back to 1.
    // O(m) time (m up to 10^9), O(1) space.
    public int SaveThePrisonerSimulate(int n, int m, int s)
    {
        int seat = s;
        for (int sweet = 1; sweet < m; sweet++)
            seat = seat == n ? 1 : seat + 1;
        return seat;
    }

    // Optimal: the last sweet lands m - 1 seats after s. Shift to 0-based ids so
    // the wrap-around is a plain modulo, then shift back.
    // O(1) time, O(1) space.
    public int SaveThePrisonerModulo(int n, int m, int s)
    {
        long zeroBased = ((long)s - 1 + m - 1) % n;   // s + m can exceed int.MaxValue
        return (int)zeroBased + 1;
    }
}
