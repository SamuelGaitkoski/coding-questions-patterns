namespace CodingPatterns.HackerRank.Sorting.CutTheSticks;

using System.Collections.Generic;

// HackerRank — Cut the Sticks
// Repeatedly: cut every stick by the length of the shortest one and discard the
// sticks that reach zero. Before each round, record how many sticks are left.
// Return those counts.
public class Solution
{
    // Basic: do exactly what the statement says, round by round.
    // O(n · rounds) = O(n^2) worst case (all lengths distinct), O(n) space.
    public int[] CutTheSticksSimulate(int[] arr)
    {
        var sticks = new List<int>(arr);
        var counts = new List<int>();

        while (sticks.Count > 0)
        {
            counts.Add(sticks.Count);
            int shortest = sticks.Min();
            for (int i = 0; i < sticks.Count; i++)
                sticks[i] -= shortest;
            sticks.RemoveAll(s => s == 0);
        }
        return counts.ToArray();
    }

    // Optimal: cutting by the minimum never changes the ORDER of the sticks —
    // each round just removes all sticks of the current smallest original
    // length. So sort once; each new distinct length at index i starts a round
    // with n - i sticks remaining. O(n log n) time, O(n) space.
    public int[] CutTheSticksSorted(int[] arr)
    {
        int[] sorted = (int[])arr.Clone();
        Array.Sort(sorted);

        var counts = new List<int>();
        for (int i = 0; i < sorted.Length; i++)
        {
            if (i == 0 || sorted[i] != sorted[i - 1])
                counts.Add(sorted.Length - i);
        }
        return counts.ToArray();
    }
}
