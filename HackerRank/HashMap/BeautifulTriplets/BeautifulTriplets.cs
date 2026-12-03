namespace CodingPatterns.HackerRank.HashMap.BeautifulTriplets;

using System.Collections.Generic;

// HackerRank — Beautiful Triplets
// arr is sorted ascending. Count triplets i < j < k with
// arr[j] - arr[i] == d and arr[k] - arr[j] == d (d >= 1).
public class Solution
{
    // Basic: try every triple of indices. O(n^3) time, O(1) space.
    public int BeautifulTripletsBruteForce(int d, int[] arr)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
            for (int j = i + 1; j < arr.Length; j++)
                for (int k = j + 1; k < arr.Length; k++)
                    if (arr[j] - arr[i] == d && arr[k] - arr[j] == d)
                        count++;
        return count;
    }

    // Optimal: a triplet is fully determined by its first value v: the others
    // must be v + d and v + 2d. Because arr is sorted and d > 0, any such values
    // automatically sit at later indices. So for each element, multiply how many
    // times v + d and v + 2d occur (counts handle repeated values).
    // O(n) time, O(n) space.
    public int BeautifulTripletsCounts(int d, int[] arr)
    {
        var count = new Dictionary<int, int>();
        foreach (int x in arr)
            count[x] = count.GetValueOrDefault(x) + 1;

        int triplets = 0;
        foreach (int v in arr)
            triplets += count.GetValueOrDefault(v + d) * count.GetValueOrDefault(v + 2 * d);
        return triplets;
    }
}
