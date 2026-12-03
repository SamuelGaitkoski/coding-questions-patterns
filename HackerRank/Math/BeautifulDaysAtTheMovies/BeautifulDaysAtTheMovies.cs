namespace CodingPatterns.HackerRank.Math.BeautifulDaysAtTheMovies;

// HackerRank — Beautiful Days at the Movies
// A day d in [i, j] is beautiful if |d - reverse(d)| is divisible by k, where
// reverse(d) reverses d's decimal digits (120 -> 21). Count beautiful days.
public class Solution
{
    // Basic: reverse each number through its string form.
    // O((j - i) · digits) time, plus a few string allocations per day.
    public int BeautifulDaysStrings(int i, int j, int k)
    {
        int count = 0;
        for (int d = i; d <= j; d++)
        {
            char[] digits = d.ToString().ToCharArray();
            Array.Reverse(digits);
            int reversed = int.Parse(new string(digits));
            if (System.Math.Abs(d - reversed) % k == 0)
                count++;
        }
        return count;
    }

    // Better: reverse arithmetically — peel the last digit with % 10 and push it
    // onto the result with * 10. Same asymptotics, no allocation or parsing.
    // O((j - i) · digits) time, O(1) space.
    public int BeautifulDaysArithmetic(int i, int j, int k)
    {
        int count = 0;
        for (int d = i; d <= j; d++)
        {
            if (System.Math.Abs(d - Reverse(d)) % k == 0)
                count++;
        }
        return count;
    }

    private static int Reverse(int x)
    {
        int reversed = 0;
        while (x > 0)
        {
            reversed = reversed * 10 + x % 10;
            x /= 10;
        }
        return reversed;
    }
}
