namespace CodingPatterns.HackerRank.Math.ChocolateFeast;

// HackerRank — Chocolate Feast
// With n money and bars costing c each, buy as many bars as possible. Every m
// wrappers can be traded for one more bar (whose wrapper can be traded too).
// Return the total number of bars eaten. (2 <= m)
public class Solution
{
    // Basic: simulate the trading rounds — trade all full batches of wrappers,
    // eat the new bars, keep their wrappers plus the leftovers, repeat.
    // O(log_m(n / c)) rounds, O(1) space.
    public int ChocolateFeastSimulate(int n, int c, int m)
    {
        int eaten = n / c;
        int wrappers = eaten;

        while (wrappers >= m)
        {
            int traded = wrappers / m;
            eaten += traded;
            wrappers = wrappers % m + traded;
        }
        return eaten;
    }

    // Optimal: every trade hands over m wrappers and gets one back, a net loss of
    // (m - 1). Trading stops once fewer than m remain — and since you always keep
    // at least the wrapper of the last bar, starting from b wrappers you can make
    // exactly (b - 1) / (m - 1) trades. O(1) time, O(1) space.
    public int ChocolateFeastFormula(int n, int c, int m)
    {
        int bought = n / c;
        if (bought == 0)
            return 0;
        return bought + (bought - 1) / (m - 1);
    }
}
