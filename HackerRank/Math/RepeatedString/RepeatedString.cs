namespace CodingPatterns.HackerRank.Math.RepeatedString;

// HackerRank — Repeated String
// s is repeated forever; count the letter 'a' in the first n characters
// (n up to 10^12).
// Secondary pattern: Strings.
public class Solution
{
    // Basic: walk all n characters of the infinite string, using i % |s| to wrap.
    // O(n) time, O(1) space — 10^12 steps at the limit, far too slow.
    public long RepeatedStringWalk(string s, long n)
    {
        long count = 0;
        for (long i = 0; i < n; i++)
        {
            if (s[(int)(i % s.Length)] == 'a')
                count++;
        }
        return count;
    }

    // Optimal: the first n characters are (n / |s|) full copies of s plus a
    // prefix of length n % |s|. Count 'a' once in s and once in that prefix.
    // O(|s|) time, O(1) space.
    public long RepeatedStringCount(string s, long n)
    {
        long fullCopies = n / s.Length;
        int remainder = (int)(n % s.Length);

        long perCopy = 0, inPrefix = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] != 'a')
                continue;
            perCopy++;
            if (i < remainder)
                inPrefix++;
        }
        return fullCopies * perCopy + inPrefix;
    }
}
