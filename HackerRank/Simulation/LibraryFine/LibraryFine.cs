namespace CodingPatterns.HackerRank.Simulation.LibraryFine;

// HackerRank — Library Fine
// A book returned on (d1, m1, y1) was due on (d2, m2, y2). The fine is:
//   returned on/before the due date   -> 0
//   late, same month and year         -> 15 × days late
//   late, same year, different month  -> 500 × months late
//   returned in a later year          -> 10000 (flat)
public class Solution
{
    // Single approach: compare from the coarsest unit (year) down to the finest
    // (day). Each tier only applies when every coarser unit is equal, which is
    // exactly the cascade below. O(1) time, O(1) space.
    public int LibraryFine(int d1, int m1, int y1, int d2, int m2, int y2)
    {
        if (y1 != y2)
            return y1 > y2 ? 10000 : 0;
        if (m1 != m2)
            return m1 > m2 ? 500 * (m1 - m2) : 0;
        return d1 > d2 ? 15 * (d1 - d2) : 0;
    }
}
