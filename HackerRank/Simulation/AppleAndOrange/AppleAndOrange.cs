namespace CodingPatterns.HackerRank.Simulation.AppleAndOrange;

// HackerRank — Apple and Orange
// Sam's house spans [s, t]. An apple tree stands at a and an orange tree at b.
// Each fruit lands at (tree + its distance); negative distances fall left.
// Return [apples landing on the house, oranges landing on the house].
public class Solution
{
    // Single approach: compute each landing spot and test it against the range.
    // Every fruit must be checked, so O(m + n) is optimal. O(1) extra space.
    public int[] CountApplesAndOranges(int s, int t, int a, int b, int[] apples, int[] oranges)
    {
        int OnHouse(int tree, int[] distances) =>
            distances.Count(d => tree + d >= s && tree + d <= t);

        return new[] { OnHouse(a, apples), OnHouse(b, oranges) };
    }
}
