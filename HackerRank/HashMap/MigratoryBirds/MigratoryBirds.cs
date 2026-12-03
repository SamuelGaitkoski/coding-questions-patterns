namespace CodingPatterns.HackerRank.HashMap.MigratoryBirds;

// HackerRank — Migratory Birds
// arr holds bird-type ids (1..5). Return the most frequently sighted id; on a
// tie, the smallest id.
public class Solution
{
    // Basic: sort, then the first longest run of equal ids wins — sorting puts
    // smaller ids first, so a strict ">" keeps the smallest on ties.
    // O(n log n) time, O(n) space.
    public int MigratoryBirdsSort(int[] arr)
    {
        int[] sorted = (int[])arr.Clone();
        Array.Sort(sorted);

        int bestId = sorted[0], bestRun = 0, run = 0;
        for (int i = 0; i < sorted.Length; i++)
        {
            run = i > 0 && sorted[i] == sorted[i - 1] ? run + 1 : 1;
            if (run > bestRun)
            {
                bestRun = run;
                bestId = sorted[i];
            }
        }
        return bestId;
    }

    // Optimal: ids are tiny and bounded, so count into an array indexed by id,
    // then scan ids upward keeping the first maximum. O(n + 5) time, O(1) space.
    public int MigratoryBirdsCount(int[] arr)
    {
        var count = new int[6];                   // ids 1..5
        foreach (int id in arr)
            count[id]++;

        int bestId = 1;
        for (int id = 2; id <= 5; id++)
        {
            if (count[id] > count[bestId])        // strict: ties keep the smaller id
                bestId = id;
        }
        return bestId;
    }
}
