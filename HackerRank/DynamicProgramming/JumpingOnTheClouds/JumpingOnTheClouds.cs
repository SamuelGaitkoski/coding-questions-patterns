namespace CodingPatterns.HackerRank.DynamicProgramming.JumpingOnTheClouds;

// HackerRank — Jumping on the Clouds
// c[i] is 0 (safe cumulus) or 1 (thundercloud). Starting on cloud 0, jump 1 or
// 2 clouds at a time without landing on a thundercloud, and reach the last
// cloud. Return the minimum number of jumps (a solution always exists).
// Secondary pattern: Greedy.
public class Solution
{
    // Basic: dynamic programming. jumps[i] = fewest jumps to reach cloud i =
    // 1 + min(jumps[i - 1], jumps[i - 2]) over safe predecessors.
    // O(n) time, O(n) space.
    public int JumpingOnCloudsDp(int[] c)
    {
        int n = c.Length;
        var jumps = new int[n];
        Array.Fill(jumps, int.MaxValue);
        jumps[0] = 0;

        for (int i = 1; i < n; i++)
        {
            if (c[i] == 1)
                continue;                                    // can't land here
            if (jumps[i - 1] != int.MaxValue)
                jumps[i] = jumps[i - 1] + 1;
            if (i >= 2 && jumps[i - 2] != int.MaxValue)
                jumps[i] = System.Math.Min(jumps[i], jumps[i - 2] + 1);
        }
        return jumps[n - 1];
    }

    // Optimal: greedy — always take the 2-jump if it lands on a safe cloud.
    // A 2-jump covers more ground for the same cost, and since thunderclouds are
    // never adjacent (a solution must exist), skipping ahead can never strand
    // us. O(n) time, O(1) space.
    public int JumpingOnCloudsGreedy(int[] c)
    {
        int jumps = 0, i = 0;
        while (i < c.Length - 1)
        {
            i += i + 2 < c.Length && c[i + 2] == 0 ? 2 : 1;
            jumps++;
        }
        return jumps;
    }
}
