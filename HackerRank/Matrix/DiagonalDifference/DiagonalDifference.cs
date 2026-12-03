namespace CodingPatterns.HackerRank.Matrix.DiagonalDifference;

// HackerRank — Diagonal Difference
// Return |sum of primary diagonal - sum of secondary diagonal| of a square matrix.
public class Solution
{
    // Basic: visit every cell and add it to whichever diagonal(s) it lies on.
    // O(n^2) time, O(1) space.
    public int DiagonalDifferenceAllCells(int[][] arr)
    {
        int n = arr.Length, primary = 0, secondary = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i == j) primary += arr[i][j];
                if (i + j == n - 1) secondary += arr[i][j];
            }
        }
        return System.Math.Abs(primary - secondary);
    }

    // Optimal: each row has exactly one cell on each diagonal — (i, i) and
    // (i, n - 1 - i) — so index them directly. O(n) time, O(1) space.
    public int DiagonalDifferenceDirect(int[][] arr)
    {
        int n = arr.Length, difference = 0;
        for (int i = 0; i < n; i++)
            difference += arr[i][i] - arr[i][n - 1 - i];
        return System.Math.Abs(difference);
    }
}
