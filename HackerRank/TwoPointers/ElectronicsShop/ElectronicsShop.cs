namespace CodingPatterns.HackerRank.TwoPointers.ElectronicsShop;

// HackerRank — Electronics Shop
// Buy exactly one keyboard and one USB drive, spending as much as possible
// without exceeding budget b. Return the amount spent, or -1 if no pair fits.
// Secondary pattern: Sorting.
public class Solution
{
    // Basic: try every keyboard with every drive. O(n · m) time, O(1) space.
    public int GetMoneySpentBruteForce(int[] keyboards, int[] drives, int b)
    {
        int best = -1;
        foreach (int k in keyboards)
            foreach (int d in drives)
                if (k + d <= b && k + d > best)
                    best = k + d;
        return best;
    }

    // Optimal: sort keyboards ascending and drives descending, then walk two
    // pointers. Over budget → the drive is too pricey for this and every pricier
    // keyboard, so move to a cheaper drive. Within budget → record it; this
    // keyboard can't do better with a cheaper drive, so try a pricier keyboard.
    // O(n log n + m log m) time, O(n + m) space for the sorted copies.
    public int GetMoneySpentTwoPointers(int[] keyboards, int[] drives, int b)
    {
        int[] k = keyboards.OrderBy(x => x).ToArray();
        int[] d = drives.OrderByDescending(x => x).ToArray();

        int best = -1, i = 0, j = 0;
        while (i < k.Length && j < d.Length)
        {
            int cost = k[i] + d[j];
            if (cost > b)
            {
                j++;
            }
            else
            {
                best = System.Math.Max(best, cost);
                i++;
            }
        }
        return best;
    }
}
