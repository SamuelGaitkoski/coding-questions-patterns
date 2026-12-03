namespace CodingPatterns.HackerRank.Simulation.BreakingTheRecords;

// HackerRank — Breaking the Records
// Given a season's game scores in order, count how many times the season-high
// was broken and how many times the season-low was broken (the first game sets
// both). Return [high breaks, low breaks].
public class Solution
{
    // Single approach: carry the running max and min; a strictly better score
    // breaks the record. O(n) time, O(1) space.
    public int[] BreakingRecords(int[] scores)
    {
        int high = scores[0], low = scores[0];
        int highBreaks = 0, lowBreaks = 0;

        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] > high)
            {
                high = scores[i];
                highBreaks++;
            }
            else if (scores[i] < low)
            {
                low = scores[i];
                lowBreaks++;
            }
        }
        return new[] { highBreaks, lowBreaks };
    }
}
