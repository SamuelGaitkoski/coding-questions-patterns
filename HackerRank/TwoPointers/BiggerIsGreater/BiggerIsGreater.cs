namespace CodingPatterns.HackerRank.TwoPointers.BiggerIsGreater;

// HackerRank — Bigger is Greater
// Rearrange the letters of w into the smallest string that is strictly greater
// than w; return "no answer" if none exists. This is "next permutation".
// Secondary pattern: Strings.
public class Solution
{
    private const string NoAnswer = "no answer";

    // Basic: from the right, find the first position i whose suffix contains a
    // bigger letter. Put the smallest such bigger letter at i, then sort the rest
    // ascending (the smallest possible tail).
    // O(n^2) to scan the suffixes, plus O(n log n) for the sort. O(n) space.
    public string BiggerIsGreaterSuffixSort(string w)
    {
        char[] s = w.ToCharArray();

        for (int i = s.Length - 2; i >= 0; i--)
        {
            int swapWith = -1;
            for (int j = i + 1; j < s.Length; j++)
            {
                if (s[j] > s[i] && (swapWith == -1 || s[j] < s[swapWith]))
                    swapWith = j;
            }

            if (swapWith != -1)
            {
                (s[i], s[swapWith]) = (s[swapWith], s[i]);
                Array.Sort(s, i + 1, s.Length - i - 1);
                return new string(s);
            }
        }
        return NoAnswer;
    }

    // Optimal: classic next permutation, O(n) time, O(n) for the char array.
    //  1. Pivot: rightmost i with s[i] < s[i + 1]. Everything right of it is
    //     non-increasing, i.e. already the largest arrangement of those letters.
    //  2. Successor: rightmost j > i with s[j] > s[i] — the smallest letter in the
    //     suffix that is bigger than the pivot (the suffix is descending).
    //  3. Swap them. The suffix is still descending, so reversing it (two
    //     pointers) makes it ascending — the same as sorting, but linear.
    public string BiggerIsGreaterNextPermutation(string w)
    {
        char[] s = w.ToCharArray();

        int i = s.Length - 2;
        while (i >= 0 && s[i] >= s[i + 1])
            i--;
        if (i < 0)
            return NoAnswer;                 // fully non-increasing: the last permutation

        int j = s.Length - 1;
        while (s[j] <= s[i])
            j--;

        (s[i], s[j]) = (s[j], s[i]);

        for (int left = i + 1, right = s.Length - 1; left < right; left++, right--)
            (s[left], s[right]) = (s[right], s[left]);

        return new string(s);
    }
}
