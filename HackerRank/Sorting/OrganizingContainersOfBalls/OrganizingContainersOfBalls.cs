namespace CodingPatterns.HackerRank.Sorting.OrganizingContainersOfBalls;

using System.Collections.Generic;

// HackerRank — Organizing Containers of Balls
// container[i][j] = number of balls of type j in container i (n x n).
// A move swaps two balls between different containers. Return "Possible" if the
// balls can be arranged so each container holds a single type, else "Impossible".
// Secondary pattern: HashMap (multiset comparison).
public class Solution
{
    // Swaps never change how many balls a container holds, nor how many balls
    // of a type exist. So the task is possible exactly when the multiset of
    // container sizes equals the multiset of type totals.

    // Basic: compute both lists, sort them, compare element by element.
    // O(n^2 + n log n) time, O(n) space.
    public string OrganizingContainersSort(int[][] container)
    {
        var (capacities, typeTotals) = Totals(container);

        Array.Sort(capacities);
        Array.Sort(typeTotals);

        return capacities.AsSpan().SequenceEqual(typeTotals) ? "Possible" : "Impossible";
    }

    // Optimal: compare the two multisets with a frequency map instead of sorting:
    // +1 per container size, -1 per type total; every count must cancel to 0.
    // O(n^2) time — just reading the matrix — O(n) space.
    public string OrganizingContainersHashMap(int[][] container)
    {
        var (capacities, typeTotals) = Totals(container);

        var balance = new Dictionary<long, int>();
        foreach (long c in capacities)
            balance[c] = balance.GetValueOrDefault(c) + 1;
        foreach (long t in typeTotals)
            balance[t] = balance.GetValueOrDefault(t) - 1;

        foreach (int count in balance.Values)
        {
            if (count != 0)
                return "Impossible";
        }
        return "Possible";
    }

    // Row sums = container capacities, column sums = type totals. Values reach
    // 10^9 and n reaches 100, so sums need a long.
    private static (long[] Capacities, long[] TypeTotals) Totals(int[][] container)
    {
        int n = container.Length;
        var capacities = new long[n];
        var typeTotals = new long[n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                capacities[i] += container[i][j];
                typeTotals[j] += container[i][j];
            }
        }
        return (capacities, typeTotals);
    }
}
