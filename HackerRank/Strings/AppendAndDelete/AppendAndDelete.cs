namespace CodingPatterns.HackerRank.Strings.AppendAndDelete;

// HackerRank — Append and Delete
// Turn s into t using EXACTLY k operations, each either "append a letter" or
// "delete the last letter" (deleting from an empty string leaves it empty).
// Return "Yes" or "No".
public class Solution
{
    // Basic: try every possible amount of s to keep. Keeping a prefix of length
    // `keep` (it must also be a prefix of t) costs (|s| - keep) deletions plus
    // (|t| - keep) appends. Leftover operations can be burned in append+delete
    // pairs (so the surplus must be even), or — only if everything was deleted —
    // as no-op deletions on the empty string (any surplus works).
    // O(|s| + |t|) time, O(1) space.
    public string AppendAndDeleteTryKeeps(string s, string t, int k)
    {
        int common = CommonPrefix(s, t);
        for (int keep = 0; keep <= common; keep++)
        {
            int ops = (s.Length - keep) + (t.Length - keep);
            if (ops > k)
                continue;
            int surplus = k - ops;
            if (surplus % 2 == 0 || keep == 0)
                return "Yes";
        }
        return "No";
    }

    // Optimal: only two keeps ever matter. Keeping the whole common prefix is the
    // cheapest plan (any shorter keep costs 2 more per character, same parity),
    // and keeping nothing unlocks free empty-string deletions. That gives:
    //   k >= |s| + |t|                       -> Yes (wipe it, waste the rest)
    //   k >= minimum and (k - minimum) even  -> Yes
    //   otherwise                            -> No
    // O(common prefix) time, O(1) space.
    public string AppendAndDeleteFormula(string s, string t, int k)
    {
        if (k >= s.Length + t.Length)
            return "Yes";

        int common = CommonPrefix(s, t);
        int minimum = (s.Length - common) + (t.Length - common);
        return k >= minimum && (k - minimum) % 2 == 0 ? "Yes" : "No";
    }

    private static int CommonPrefix(string a, string b)
    {
        int i = 0;
        while (i < a.Length && i < b.Length && a[i] == b[i])
            i++;
        return i;
    }
}
