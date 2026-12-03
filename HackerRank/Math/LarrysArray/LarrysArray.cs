namespace CodingPatterns.HackerRank.Math.LarrysArray;

// HackerRank — Larry's Array
// A is a permutation of 1..n. One move rotates any three consecutive elements:
// ABC -> BCA (or, repeated, BCA -> CAB). Return "YES" if A can be sorted, else "NO".
// Secondary pattern: Sorting (permutation parity).
public class Solution
{
    // Basic: actually sort it with rotations. Bring 1, then 2, … into place,
    // moving each value left two steps at a time (rotate twice: ABC -> CAB) or
    // one step (rotate once: ABC -> BCA, which moves B to the front). The first
    // n - 2 values can always be placed; whether the last two end up in order
    // decides the answer. O(n^2) time, O(n) space for the working copy.
    public string LarrysArraySimulate(int[] A)
    {
        int[] a = (int[])A.Clone();
        int n = a.Length;

        for (int target = 0; target < n - 2; target++)
        {
            int pos = Array.IndexOf(a, target + 1, target);

            while (pos - target >= 2)              // jump two left: ABC -> CAB
            {
                Rotate(a, pos - 2);
                Rotate(a, pos - 2);
                pos -= 2;
            }
            if (pos - target == 1)                 // one left: (x, v, y) -> (v, y, x)
                Rotate(a, target);
        }
        return n < 2 || a[n - 2] < a[n - 1] ? "YES" : "NO";
    }

    // ABC -> BCA on a[i], a[i + 1], a[i + 2].
    private static void Rotate(int[] a, int i) =>
        (a[i], a[i + 1], a[i + 2]) = (a[i + 1], a[i + 2], a[i]);

    // Optimal: a 3-rotation is two swaps, so it never changes the permutation's
    // parity — and rotations of adjacent triples can produce every even
    // permutation. So A is sortable iff it is an even permutation.
    // Parity without counting inversions: a permutation with `cycles` cycles is
    // a product of (n - cycles) swaps. O(n) time, O(n) space for visited flags.
    public string LarrysArrayParity(int[] A)
    {
        int n = A.Length;
        var visited = new bool[n];
        int cycles = 0;

        for (int start = 0; start < n; start++)
        {
            if (visited[start])
                continue;
            cycles++;
            for (int i = start; !visited[i]; i = A[i] - 1)   // follow i -> A[i] - 1
                visited[i] = true;
        }

        return (n - cycles) % 2 == 0 ? "YES" : "NO";
    }
}
