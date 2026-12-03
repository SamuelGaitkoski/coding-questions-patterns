namespace CodingPatterns.HackerRank.Math.HalloweenSale;

// HackerRank — Halloween Sale
// The first game costs p; each next one costs d less, until the price would be
// <= m — from then on every game costs m. With s money, how many games can be
// bought? (1 <= m <= p)
// Secondary pattern: Binary Search (on the arithmetic-series prefix).
public class Solution
{
    // Basic: buy games one at a time at the current price until money runs out.
    // O(answer) time — up to s / m purchases — O(1) space.
    public int HowManyGamesSimulate(int p, int d, int m, int s)
    {
        int games = 0, price = p;
        while (s >= price)
        {
            s -= price;
            games++;
            price = System.Math.Max(price - d, m);
        }
        return games;
    }

    // Optimal: split the price list into two phases.
    //  1. The decreasing phase p, p-d, p-2d, … has K = ceil((p - m) / d) prices
    //     above m. The cost of the first t of them is an arithmetic series,
    //     t·p - d·t(t-1)/2, increasing in t — so binary-search the largest
    //     affordable t.
    //  2. If the whole decreasing phase is affordable, the rest goes on games at m.
    // O(log K) time, O(1) space.
    public int HowManyGamesSeries(int p, int d, int m, int s)
    {
        long decreasing = p > m ? (p - m + d - 1) / d : 0;    // K

        long Cost(long t) => t * p - (long)d * t * (t - 1) / 2;

        long lo = 0, hi = decreasing;                          // largest t with Cost(t) <= s
        while (lo < hi)
        {
            long mid = (lo + hi + 1) / 2;
            if (Cost(mid) <= s) lo = mid;
            else hi = mid - 1;
        }

        if (lo < decreasing)
            return (int)lo;                                    // ran out mid-discount

        return (int)(lo + (s - Cost(lo)) / m);                 // flat-price phase
    }
}
