namespace CodingPatterns.HackerRank.BitManipulation.AcmIcpcTeam;

using System.Numerics;

// HackerRank — ACM ICPC Team
// topic[i] is a binary string: character j is '1' if person i knows topic j.
// A two-person team knows the union of its members' topics. Return
// [maximum topics a team can know, number of teams that reach it].
public class Solution
{
    // Basic: for every pair, walk the strings character by character.
    // O(n^2 · m) time, O(1) space.
    public int[] AcmTeamStrings(string[] topic)
    {
        int best = 0, teams = 0;
        for (int a = 0; a < topic.Length; a++)
        {
            for (int b = a + 1; b < topic.Length; b++)
            {
                int known = 0;
                for (int j = 0; j < topic[a].Length; j++)
                {
                    if (topic[a][j] == '1' || topic[b][j] == '1')
                        known++;
                }
                Record(known, ref best, ref teams);
            }
        }
        return new[] { best, teams };
    }

    // Optimal: pack each person's topics into 64-bit words once. A team's
    // union is a bitwise OR, and "how many topics" is a population count — the
    // CPU handles 64 topics per instruction. O(n·m) packing + O(n^2 · m / 64)
    // pair work, O(n · m / 64) space.
    public int[] AcmTeamBitsets(string[] topic)
    {
        int n = topic.Length, m = topic[0].Length;
        int words = (m + 63) / 64;

        var bits = new ulong[n][];
        for (int p = 0; p < n; p++)
        {
            bits[p] = new ulong[words];
            for (int j = 0; j < m; j++)
            {
                if (topic[p][j] == '1')
                    bits[p][j / 64] |= 1UL << (j % 64);
            }
        }

        int best = 0, teams = 0;
        for (int a = 0; a < n; a++)
        {
            for (int b = a + 1; b < n; b++)
            {
                int known = 0;
                for (int w = 0; w < words; w++)
                    known += BitOperations.PopCount(bits[a][w] | bits[b][w]);
                Record(known, ref best, ref teams);
            }
        }
        return new[] { best, teams };
    }

    private static void Record(int known, ref int best, ref int teams)
    {
        if (known > best)
        {
            best = known;
            teams = 1;
        }
        else if (known == best)
        {
            teams++;
        }
    }
}
