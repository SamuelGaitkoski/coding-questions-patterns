namespace CodingPatterns.HackerRank.Math.TaumAndBday;

// HackerRank — Taum and B'day
// Buy b black and w white gifts. A black gift costs bc, a white one wc, and any
// gift can be recoloured for z. Return the minimum total cost (values up to 10^9).
public class Solution
{
    // Single approach: each colour is bought the cheaper of two ways — directly,
    // or as the other colour plus a recolour. The choices are independent, so
    // the minimum per colour gives the minimum total. O(1) time, O(1) space.
    public long TaumBday(long b, long w, long bc, long wc, long z)
    {
        long blackPrice = System.Math.Min(bc, wc + z);
        long whitePrice = System.Math.Min(wc, bc + z);
        return b * blackPrice + w * whitePrice;
    }
}
