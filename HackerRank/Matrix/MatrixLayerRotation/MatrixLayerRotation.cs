namespace CodingPatterns.HackerRank.Matrix.MatrixLayerRotation;

using System.Collections.Generic;

// HackerRank — Matrix Layer Rotation
// Rotate every concentric layer ("ring") of an m x n matrix anticlockwise by r
// positions (r up to 10^9). min(m, n) is even, so every layer is a proper ring.
// Return the rotated matrix.
public class Solution
{
    // Basic: move each ring one step at a time. r can be huge, but a ring of
    // length L returns to its start after L steps, so only r % L steps matter.
    // O(m · n · (m + n)) worst case (each ring rotated up to L - 1 times),
    // O(m + n) space for one ring's coordinates.
    public int[][] MatrixRotationStepByStep(int[][] matrix, int r)
    {
        int[][] result = matrix.Select(row => (int[])row.Clone()).ToArray();
        int layers = System.Math.Min(result.Length, result[0].Length) / 2;

        for (int layer = 0; layer < layers; layer++)
        {
            List<(int Row, int Col)> ring = Ring(result.Length, result[0].Length, layer);
            int steps = r % ring.Count;

            for (int s = 0; s < steps; s++)
            {
                // One anticlockwise step = every cell takes the value of the next
                // cell in clockwise order.
                int first = result[ring[0].Row][ring[0].Col];
                for (int i = 0; i < ring.Count - 1; i++)
                    result[ring[i].Row][ring[i].Col] = result[ring[i + 1].Row][ring[i + 1].Col];
                result[ring[^1].Row][ring[^1].Col] = first;
            }
        }
        return result;
    }

    // Optimal: rotating a ring by r is just re-indexing — after the rotation,
    // position i holds what was at position (i + r) % L. Read the ring once and
    // write each cell once. O(m · n) time, O(m + n) space per ring.
    public int[][] MatrixRotationIndexShift(int[][] matrix, int r)
    {
        int m = matrix.Length, n = matrix[0].Length;
        var result = new int[m][];
        for (int i = 0; i < m; i++)
            result[i] = new int[n];

        for (int layer = 0; layer < System.Math.Min(m, n) / 2; layer++)
        {
            List<(int Row, int Col)> ring = Ring(m, n, layer);
            int shift = r % ring.Count;

            for (int i = 0; i < ring.Count; i++)
            {
                var (srcRow, srcCol) = ring[(i + shift) % ring.Count];
                var (dstRow, dstCol) = ring[i];
                result[dstRow][dstCol] = matrix[srcRow][srcCol];
            }
        }
        return result;
    }

    // Coordinates of one layer in clockwise order, starting at its top-left:
    // top row →, right column ↓, bottom row ←, left column ↑.
    private static List<(int Row, int Col)> Ring(int m, int n, int layer)
    {
        int top = layer, left = layer, bottom = m - 1 - layer, right = n - 1 - layer;
        var ring = new List<(int, int)>();

        for (int c = left; c < right; c++) ring.Add((top, c));
        for (int row = top; row < bottom; row++) ring.Add((row, right));
        for (int c = right; c > left; c--) ring.Add((bottom, c));
        for (int row = bottom; row > top; row--) ring.Add((row, left));

        return ring;
    }
}
