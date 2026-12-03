namespace CodingPatterns.HackerRank.Math.CircularArrayRotation;

// HackerRank — Circular Array Rotation
// Rotate array a to the right k times (the last element moves to the front each
// time), then answer queries: the value at each queried index.
public class Solution
{
    // Basic: perform the rotations one at a time on a copy (k % n of them —
    // n rotations restore the array), then read the queries.
    // O(n · min(k, n) + q) time, O(n) space.
    public int[] CircularArrayRotationSimulate(int[] a, int k, int[] queries)
    {
        int[] arr = (int[])a.Clone();
        int n = arr.Length;

        for (int step = 0; step < k % n; step++)
        {
            int last = arr[n - 1];
            Array.Copy(arr, 0, arr, 1, n - 1);       // shift everything right by one
            arr[0] = last;
        }
        return queries.Select(q => arr[q]).ToArray();
    }

    // Optimal: never rotate. After k right-rotations, the value at index q came
    // from index (q - k) mod n. Answer each query by index arithmetic.
    // O(q) time, O(1) extra space (beyond the output).
    public int[] CircularArrayRotationIndex(int[] a, int k, int[] queries)
    {
        int n = a.Length;
        int shift = k % n;
        return queries.Select(q => a[(q - shift + n) % n]).ToArray();
    }
}
