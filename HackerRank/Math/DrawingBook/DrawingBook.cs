namespace CodingPatterns.HackerRank.Math.DrawingBook;

// HackerRank — Drawing Book
// A book has pages 1..n; page 1 is alone on the right of the first spread, then
// spreads show (2,3), (4,5), … Starting from the front or the back, return the
// minimum number of page turns to reach page p.
public class Solution
{
    // Basic: turn pages from the front until p is visible, then from the back,
    // and take the smaller count. O(n) time, O(1) space.
    public int PageCountSimulate(int n, int p)
    {
        int fromFront = 0;
        for (int left = 0; left + 1 < p; left += 2)    // spread shows (left, left + 1)
            fromFront++;

        int fromBack = 0;
        int lastLeft = n / 2 * 2;                                 // left page of the final spread
        for (int left = lastLeft; left > p; left -= 2)
            fromBack++;

        return System.Math.Min(fromFront, fromBack);
    }

    // Optimal: page p sits on spread p / 2 (spread 0 = cover + page 1). The last
    // spread is n / 2. Turns from the front = p / 2, from the back = n/2 - p/2.
    // O(1) time, O(1) space.
    public int PageCountFormula(int n, int p) =>
        System.Math.Min(p / 2, n / 2 - p / 2);
}
