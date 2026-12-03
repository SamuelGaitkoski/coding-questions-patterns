namespace CodingPatterns.HackerRank.BinarySearch.IntroToTutorialChallenges;

// HackerRank — Intro to Tutorial Challenges
// arr is sorted ascending and contains V exactly once. Return V's index.
public class Solution
{
    // Basic: linear search — ignores the fact that arr is sorted.
    // O(n) time, O(1) space.
    public int IntroTutorialLinear(int V, int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == V)
                return i;
        }
        return -1;
    }

    // Optimal: binary search — each comparison with the middle element rules
    // out half of the remaining range. O(log n) time, O(1) space.
    public int IntroTutorialBinarySearch(int V, int[] arr)
    {
        int lo = 0, hi = arr.Length - 1;
        while (lo <= hi)
        {
            int mid = lo + (hi - lo) / 2;          // avoids (lo + hi) overflow
            if (arr[mid] == V) return mid;
            if (arr[mid] < V) lo = mid + 1;
            else hi = mid - 1;
        }
        return -1;
    }
}
