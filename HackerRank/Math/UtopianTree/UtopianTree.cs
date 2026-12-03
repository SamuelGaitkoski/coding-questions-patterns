namespace CodingPatterns.HackerRank.Math.UtopianTree;

// HackerRank — Utopian Tree
// A tree starts 1 m tall. Each year has two growth cycles: in spring its height
// doubles, in summer it grows 1 m. Return its height after n cycles (0 <= n <= 60).
public class Solution
{
    // Basic: play the cycles forward. O(n) time, O(1) space.
    public long UtopianTreeSimulate(int n)
    {
        long height = 1;
        for (int cycle = 1; cycle <= n; cycle++)
            height = cycle % 2 == 1 ? height * 2 : height + 1;
        return height;
    }

    // Optimal: each full year maps h -> 2h + 1, which keeps h of the form
    // 2^k - 1 (all ones in binary: double = shift left, +1 = set the new bit).
    // After y = n / 2 full years the height is 2^(y+1) - 1; an extra spring
    // (odd n) doubles that to 2^(y+2) - 2. O(1) time, O(1) space.
    public long UtopianTreeBits(int n)
    {
        int years = n / 2;
        long afterYears = (1L << (years + 1)) - 1;
        return n % 2 == 0 ? afterYears : afterYears << 1;
    }
}
