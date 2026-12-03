namespace CodingPatterns.HackerRank.Sorting.FlatlandSpaceStations;

// HackerRank — Flatland Space Stations
// Cities 0..n-1 lie on a line; some of them (c) have space stations. Return the
// largest distance any city has to its nearest station.
public class Solution
{
    // Basic: for every city, check every station. O(n · m) time, O(1) space.
    public int FlatlandSpaceStationsBruteForce(int n, int[] c)
    {
        int worst = 0;
        for (int city = 0; city < n; city++)
        {
            int nearest = int.MaxValue;
            foreach (int station in c)
                nearest = System.Math.Min(nearest, System.Math.Abs(city - station));
            worst = System.Math.Max(worst, nearest);
        }
        return worst;
    }

    // Optimal: sort the stations. The worst city is either before the first
    // station (distance c[0]), after the last (n - 1 - c[last]), or in the middle
    // of a gap between neighbouring stations (gap / 2, rounded down).
    // O(m log m) time — independent of n — O(m) space for the sorted copy.
    public int FlatlandSpaceStationsGaps(int n, int[] c)
    {
        int[] stations = (int[])c.Clone();
        Array.Sort(stations);

        int worst = System.Math.Max(stations[0], n - 1 - stations[^1]);
        for (int i = 1; i < stations.Length; i++)
            worst = System.Math.Max(worst, (stations[i] - stations[i - 1]) / 2);
        return worst;
    }
}
