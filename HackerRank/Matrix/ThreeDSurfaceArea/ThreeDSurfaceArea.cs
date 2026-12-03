namespace CodingPatterns.HackerRank.Matrix.ThreeDSurfaceArea;

// HackerRank — 3D Surface Area
// A[i][j] is the height of a stack of unit cubes on cell (i, j) of an H x W
// board. Return the total surface area of the resulting shape (bottom included).
public class Solution
{
    // Basic: look at every single unit cube and count its 6 faces, one by one.
    // A face is visible unless another cube touches it. O(H · W · maxHeight)
    // time (one step per cube), O(1) space.
    public int SurfaceAreaPerCube(int[][] A)
    {
        int H = A.Length, W = A[0].Length;
        int area = 0;

        for (int i = 0; i < H; i++)
        {
            for (int j = 0; j < W; j++)
            {
                for (int level = 1; level <= A[i][j]; level++)
                {
                    if (level == A[i][j]) area++;    // top: nothing stacked on it
                    if (level == 1) area++;          // bottom: resting on the floor

                    // A side face is covered only if the neighbour's stack reaches this level.
                    if (HeightAt(A, i - 1, j) < level) area++;
                    if (HeightAt(A, i + 1, j) < level) area++;
                    if (HeightAt(A, i, j - 1) < level) area++;
                    if (HeightAt(A, i, j + 1) < level) area++;
                }
            }
        }
        return area;
    }

    // Optimal: count whole stacks, not cubes. A non-empty stack always shows
    // exactly 1 top + 1 bottom. Towards each neighbour it shows the part that
    // sticks out above it: max(0, h - neighbour). O(H · W) time, O(1) space.
    public int SurfaceAreaPerStack(int[][] A)
    {
        int H = A.Length, W = A[0].Length;
        int area = 0;

        for (int i = 0; i < H; i++)
        {
            for (int j = 0; j < W; j++)
            {
                int h = A[i][j];
                if (h == 0)
                    continue;

                area += 2;
                area += System.Math.Max(0, h - HeightAt(A, i - 1, j));
                area += System.Math.Max(0, h - HeightAt(A, i + 1, j));
                area += System.Math.Max(0, h - HeightAt(A, i, j - 1));
                area += System.Math.Max(0, h - HeightAt(A, i, j + 1));
            }
        }
        return area;
    }

    // Off the board counts as height 0, so edge stacks expose their full side.
    private static int HeightAt(int[][] A, int i, int j) =>
        i >= 0 && i < A.Length && j >= 0 && j < A[0].Length ? A[i][j] : 0;
}
