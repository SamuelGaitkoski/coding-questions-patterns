namespace CodingPatterns.HackerRank.HashMap.SalesByMatch;

using System.Collections.Generic;

// HackerRank — Sales by Match
// ar lists sock colours; return how many matching pairs can be formed.
public class Solution
{
    // Basic: sort so equal colours sit next to each other, then pair neighbours.
    // O(n log n) time, O(n) space for the sorted copy.
    public int SockMerchantSort(int[] ar)
    {
        int[] socks = (int[])ar.Clone();
        Array.Sort(socks);

        int pairs = 0;
        for (int i = 0; i + 1 < socks.Length; i++)
        {
            if (socks[i] == socks[i + 1])
            {
                pairs++;
                i++;                              // both socks are used
            }
        }
        return pairs;
    }

    // Optimal: one pass with a set of "unmatched" colours. Seeing a colour that's
    // already waiting completes a pair (remove it); otherwise it starts waiting.
    // O(n) time, O(distinct colours) space.
    public int SockMerchantHashSet(int[] ar)
    {
        var waiting = new HashSet<int>();
        int pairs = 0;
        foreach (int colour in ar)
        {
            if (!waiting.Add(colour))             // Add returns false if already present
            {
                waiting.Remove(colour);
                pairs++;
            }
        }
        return pairs;
    }
}
