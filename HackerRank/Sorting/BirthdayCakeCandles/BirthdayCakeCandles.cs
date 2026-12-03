namespace CodingPatterns.HackerRank.Sorting.BirthdayCakeCandles;

// HackerRank — Birthday Cake Candles
// Return how many candles share the tallest height.
public class Solution
{
    // Basic: sort descending and count how many leading candles equal the first.
    // O(n log n) time, O(n) space for the sorted copy.
    public int BirthdayCakeCandlesSort(int[] candles)
    {
        int[] sorted = candles.OrderByDescending(h => h).ToArray();
        int count = 0;
        while (count < sorted.Length && sorted[count] == sorted[0])
            count++;
        return count;
    }

    // Optimal: one pass tracking the tallest height so far and how many times
    // it has been seen; a new maximum resets the count to 1.
    // O(n) time, O(1) space.
    public int BirthdayCakeCandlesOnePass(int[] candles)
    {
        int tallest = int.MinValue, count = 0;
        foreach (int h in candles)
        {
            if (h > tallest)
            {
                tallest = h;
                count = 1;
            }
            else if (h == tallest)
            {
                count++;
            }
        }
        return count;
    }
}
