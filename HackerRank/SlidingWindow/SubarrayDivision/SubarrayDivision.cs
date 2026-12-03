namespace CodingPatterns.HackerRank.SlidingWindow.SubarrayDivision;

// HackerRank — Subarray Division (a.k.a. "Birthday Chocolate")
// Count the contiguous segments of length m whose values sum to d.
public class Solution
{
    // Basic: for every starting index, add up the next m squares.
    // O(n · m) time, O(1) space.
    public int BirthdayBruteForce(int[] s, int d, int m)
    {
        int ways = 0;
        for (int start = 0; start + m <= s.Length; start++)
        {
            int sum = 0;
            for (int i = start; i < start + m; i++)
                sum += s[i];
            if (sum == d)
                ways++;
        }
        return ways;
    }

    // Optimal: fixed-size sliding window. Moving the window one step right adds
    // the new element and subtracts the one that fell off — O(1) per step
    // instead of re-summing m values. O(n) time, O(1) space.
    public int BirthdaySlidingWindow(int[] s, int d, int m)
    {
        int ways = 0, sum = 0;
        for (int i = 0; i < s.Length; i++)
        {
            sum += s[i];                          // element enters the window
            if (i >= m)
                sum -= s[i - m];                  // element leaves the window
            if (i >= m - 1 && sum == d)           // window is full
                ways++;
        }
        return ways;
    }
}
