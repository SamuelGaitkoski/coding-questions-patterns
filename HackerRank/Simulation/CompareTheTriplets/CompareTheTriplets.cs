namespace CodingPatterns.HackerRank.Simulation.CompareTheTriplets;

// HackerRank — Compare the Triplets
// Alice and Bob are rated in three categories. For each category, whoever scores
// higher gets a point (no point on a tie). Return [Alice's points, Bob's points].
public class Solution
{
    // Single approach: walk the two arrays in lockstep. Works for any length,
    // not just 3. O(n) time, O(1) space.
    public int[] CompareTriplets(int[] a, int[] b)
    {
        int alice = 0, bob = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] > b[i]) alice++;
            else if (b[i] > a[i]) bob++;
        }
        return new[] { alice, bob };
    }
}
