namespace CodingPatterns.HackerRank.Simulation.BillDivision;

// HackerRank — Bill Division
// Anna and Brian split the bill evenly, except item k, which Anna didn't eat.
// Brian charged Anna `charged`. Return "Bon Appetit" if that's fair, otherwise
// the amount Brian owes back (as a string).
public class Solution
{
    // Single approach: Anna's fair share is half of everything except item k.
    // One pass over the bill. O(n) time, O(1) space.
    public string BonAppetit(int[] bill, int k, int charged)
    {
        int shared = 0;
        foreach (int cost in bill)
            shared += cost;
        shared -= bill[k];                        // the item only Brian ate

        int fair = shared / 2;                    // HackerRank guarantees this divides evenly
        return charged == fair ? "Bon Appetit" : (charged - fair).ToString();
    }
}
