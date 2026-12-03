namespace CodingPatterns.HackerRank.Strings.DesignerPdfViewer;

// HackerRank — Designer PDF Viewer
// h[0..25] gives the height of each lowercase letter, and every letter is 1 mm
// wide. Return the area of the highlight rectangle around a word: its width
// (the word's length) times the height of its tallest letter.
public class Solution
{
    // Single approach: one pass for the tallest letter, using c - 'a' to index
    // the height table directly. O(L) time for a word of length L, O(1) space.
    public int DesignerPdfViewer(int[] h, string word)
    {
        int tallest = 0;
        foreach (char c in word)
            tallest = System.Math.Max(tallest, h[c - 'a']);
        return tallest * word.Length;
    }
}
