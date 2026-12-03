namespace CodingPatterns.HackerRank.HashMap.PickingNumbers;

// HackerRank — Picking Numbers
// Return the size of the largest subset of a in which any two elements differ
// by at most 1. (Values are 1..99.)
// Secondary pattern: counting (frequency array).
public class Solution
{
    // Basic: a valid subset uses only values v and v + 1 for some v. For every
    // element, try v = that element and count how many elements equal v or v + 1.
    // O(n^2) time, O(1) space.
    public int PickingNumbersBruteForce(int[] a)
    {
        int best = 0;
        foreach (int v in a)
        {
            int count = 0;
            foreach (int x in a)
            {
                if (x == v || x == v + 1)
                    count++;
            }
            best = System.Math.Max(best, count);
        }
        return best;
    }

    // Optimal: count each value once, then the best window is the largest
    // freq[v] + freq[v + 1]. O(n + V) time, O(V) space (V = value range, 100).
    public int PickingNumbersFrequency(int[] a)
    {
        const int MaxValue = 100;
        var freq = new int[MaxValue + 2];         // +2 so freq[v + 1] is always in range
        foreach (int x in a)
            freq[x]++;

        int best = 0;
        for (int v = 0; v <= MaxValue; v++)
            best = System.Math.Max(best, freq[v] + freq[v + 1]);
        return best;
    }
}
