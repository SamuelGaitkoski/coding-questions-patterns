namespace CodingPatterns.HackerRank.Simulation.TheHurdleRace;

// HackerRank — The Hurdle Race
// A runner can jump k high; each dose of potion adds 1. Return the minimum doses
// needed to clear every hurdle (0 if none are needed).
public class Solution
{
    // Single approach: only the tallest hurdle matters. O(n) time, O(1) space.
    public int HurdleRace(int k, int[] height) =>
        System.Math.Max(0, height.Max() - k);
}
