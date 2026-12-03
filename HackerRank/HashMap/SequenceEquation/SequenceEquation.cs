namespace CodingPatterns.HackerRank.HashMap.SequenceEquation;

// HackerRank — Sequence Equation
// p is a permutation of 1..n (p(1) is p[0]). For each x = 1..n, find y with
// p(p(y)) = x. Return those y values in order of x.
public class Solution
{
    // Basic: for each x, search for i with p(i) = x, then search for y with
    // p(y) = i. Two linear scans per x. O(n^2) time, O(1) extra space.
    public int[] PermutationEquationSearch(int[] p)
    {
        int n = p.Length;
        var result = new int[n];
        for (int x = 1; x <= n; x++)
        {
            int i = Array.IndexOf(p, x) + 1;       // p(i) = x
            int y = Array.IndexOf(p, i) + 1;       // p(y) = i
            result[x - 1] = y;
        }
        return result;
    }

    // Optimal: "find the position of a value" is the inverse permutation. Build
    // it once (inv[p(i)] = i), then y = inv[inv[x]]. O(n) time, O(n) space.
    public int[] PermutationEquationInverse(int[] p)
    {
        int n = p.Length;
        var inv = new int[n + 1];                  // 1-indexed
        for (int i = 1; i <= n; i++)
            inv[p[i - 1]] = i;

        var result = new int[n];
        for (int x = 1; x <= n; x++)
            result[x - 1] = inv[inv[x]];
        return result;
    }
}
