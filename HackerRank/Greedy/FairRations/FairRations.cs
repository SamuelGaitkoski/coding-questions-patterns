namespace CodingPatterns.HackerRank.Greedy.FairRations;

// HackerRank — Fair Rations
// B[i] is how many loaves person i holds. Each handout gives one loaf to some
// person AND one to an adjacent person. Make everyone's count even using as
// few loaves as possible; return the count, or "NO" if it can't be done.
public class Solution
{
    // Basic: greedy simulation. Walk left to right; whenever someone is odd,
    // hand a loaf to them and to the next person (the only neighbour left that
    // can still fix them). If the last person ends odd, it's impossible.
    // O(n) time, O(n) space for the working copy.
    public string FairRationsSimulate(int[] B)
    {
        int[] b = (int[])B.Clone();
        int loaves = 0;
        for (int i = 0; i < b.Length - 1; i++)
        {
            if (b[i] % 2 == 1)
            {
                b[i]++;
                b[i + 1]++;
                loaves += 2;
            }
        }
        return b[^1] % 2 == 0 ? loaves.ToString() : "NO";
    }

    // Optimal: only parity matters. Each handout adds 2 loaves in total, so an
    // odd total can never become all-even → "NO". Otherwise the greedy pairs
    // odd people up in order: the 1st with the 2nd, the 3rd with the 4th, …,
    // and fixing a pair at positions p < q costs 2·(q - p) loaves (every person
    // in between gets flipped twice). Read positions only — no simulation.
    // O(n) time, O(1) space.
    public string FairRationsParityPairs(int[] B)
    {
        int loaves = 0;
        int openOdd = -1;                          // index of an unmatched odd person
        for (int i = 0; i < B.Length; i++)
        {
            if (B[i] % 2 == 0)
                continue;
            if (openOdd == -1)
            {
                openOdd = i;
            }
            else
            {
                loaves += 2 * (i - openOdd);
                openOdd = -1;
            }
        }
        return openOdd == -1 ? loaves.ToString() : "NO";
    }
}
