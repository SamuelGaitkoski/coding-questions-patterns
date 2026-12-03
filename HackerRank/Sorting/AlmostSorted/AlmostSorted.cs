namespace CodingPatterns.HackerRank.Sorting.AlmostSorted;

// HackerRank — Almost Sorted
// Given distinct integers, decide whether ONE operation sorts them ascending:
// swapping two elements, or reversing one contiguous segment. Prefer swap when
// both work. Output (lines joined with '\n', indices 1-based):
//   "yes"                       already sorted
//   "yes\nswap l r"             one swap sorts it
//   "yes\nreverse l r"          one reversal sorts it
//   "no"                        neither works
public class Solution
{
    // Basic: compare with a sorted copy. The first and last mismatched positions
    // are the only candidates for the swap ends or the reversal ends; try each
    // operation on a copy and see if it matches.
    // O(n log n) time (the sort), O(n) space.
    public string AlmostSortedCompareToSorted(int[] arr)
    {
        int[] sorted = (int[])arr.Clone();
        Array.Sort(sorted);

        int l = 0;
        while (l < arr.Length && arr[l] == sorted[l]) l++;
        if (l == arr.Length)
            return "yes";
        int r = arr.Length - 1;
        while (arr[r] == sorted[r]) r--;

        int[] swapped = (int[])arr.Clone();
        (swapped[l], swapped[r]) = (swapped[r], swapped[l]);
        if (swapped.SequenceEqual(sorted))
            return $"yes\nswap {l + 1} {r + 1}";

        int[] reversed = (int[])arr.Clone();
        Array.Reverse(reversed, l, r - l + 1);
        if (reversed.SequenceEqual(sorted))
            return $"yes\nreverse {l + 1} {r + 1}";

        return "no";
    }

    // Optimal: no sorted copy needed. The segment to fix starts at the FIRST
    // descent (arr[i] > arr[i + 1]) and ends at the end of the LAST descent.
    // Everything outside is already sorted, so try the swap and the reversal in
    // place, check sortedness in one pass, and undo.
    // O(n) time, O(1) extra space.
    public string AlmostSortedDescents(int[] arr)
    {
        int n = arr.Length;

        int l = 0;
        while (l < n - 1 && arr[l] < arr[l + 1]) l++;
        if (l == n - 1)
            return "yes";
        int r = n - 1;
        while (arr[r - 1] < arr[r]) r--;

        string answer = "no";

        Swap(arr, l, r);
        if (IsSorted(arr))
            answer = $"yes\nswap {l + 1} {r + 1}";
        Swap(arr, l, r);                                   // undo

        if (answer == "no")
        {
            Array.Reverse(arr, l, r - l + 1);
            if (IsSorted(arr))
                answer = $"yes\nreverse {l + 1} {r + 1}";
            Array.Reverse(arr, l, r - l + 1);              // undo: leave input untouched
        }
        return answer;
    }

    private static void Swap(int[] a, int i, int j) => (a[i], a[j]) = (a[j], a[i]);

    private static bool IsSorted(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i - 1] > a[i])
                return false;
        }
        return true;
    }
}
