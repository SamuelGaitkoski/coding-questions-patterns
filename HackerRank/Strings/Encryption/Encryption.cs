namespace CodingPatterns.HackerRank.Strings.Encryption;

using System.Text;

// HackerRank — Encryption
// Remove spaces (length L), write the text row by row into a grid with
// rows <= cols, floor(sqrt L) <= rows <= cols <= ceil(sqrt L) and rows * cols >= L
// (smallest such area), then read it column by column, separating columns with
// a space.
// Secondary pattern: Matrix (index arithmetic on an implicit grid).
public class Solution
{
    // Basic: actually build the grid, then read each column top to bottom,
    // skipping the empty cells of a short last row.
    // O(L) time, O(rows · cols) space for the grid.
    public string EncryptionGrid(string s)
    {
        string text = s.Replace(" ", "");
        var (rows, cols) = GridSize(text.Length);

        var grid = new char?[rows, cols];
        for (int i = 0; i < text.Length; i++)
            grid[i / cols, i % cols] = text[i];

        var sb = new StringBuilder();
        for (int c = 0; c < cols; c++)
        {
            if (c > 0)
                sb.Append(' ');
            for (int r = 0; r < rows; r++)
            {
                if (grid[r, c] is char ch)
                    sb.Append(ch);
            }
        }
        return sb.ToString();
    }

    // Optimal: the grid is implicit. Column c holds text[c], text[c + cols],
    // text[c + 2·cols], … so stride through the string directly. Only the
    // column count matters. O(L) time, O(L) for the output only.
    public string EncryptionStride(string s)
    {
        string text = s.Replace(" ", "");
        int cols = GridSize(text.Length).Cols;

        var sb = new StringBuilder(text.Length + cols);
        for (int c = 0; c < cols; c++)
        {
            if (c > 0)
                sb.Append(' ');
            for (int i = c; i < text.Length; i += cols)
                sb.Append(text[i]);
        }
        return sb.ToString();
    }

    // cols = ceil(sqrt L); rows = floor(sqrt L), bumped by one if the grid is too
    // small. Integer arithmetic avoids floating-point surprises at perfect squares.
    private static (int Rows, int Cols) GridSize(int length)
    {
        int rows = (int)System.Math.Sqrt(length);
        while (rows * rows > length) rows--;               // guard against rounding up
        while ((rows + 1) * (rows + 1) <= length) rows++;  // guard against rounding down

        int cols = rows * rows == length ? rows : rows + 1;
        if (rows * cols < length)
            rows++;
        return (rows, cols);
    }
}
