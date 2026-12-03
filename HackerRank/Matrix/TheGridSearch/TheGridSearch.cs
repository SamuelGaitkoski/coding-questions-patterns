namespace CodingPatterns.HackerRank.Matrix.TheGridSearch;

// HackerRank — The Grid Search
// Given an R x C grid of digits G and an r x c pattern P (rows as strings),
// return "YES" if P appears as a contiguous block somewhere in G, else "NO".
// Secondary pattern: Strings (Rabin–Karp rolling hash, lifted to 2-D).
public class Solution
{
    // Basic: try every top-left corner and compare the block row by row.
    // O(R · C · r · c) worst case (each comparison can almost match), O(1) space.
    public string GridSearchBruteForce(string[] G, string[] P)
    {
        for (int top = 0; top + P.Length <= G.Length; top++)
        {
            for (int left = 0; left + P[0].Length <= G[0].Length; left++)
            {
                if (MatchesAt(G, P, top, left))
                    return "YES";
            }
        }
        return "NO";
    }

    // Optimal: 2-D Rabin–Karp.
    //  1. Hash every width-c window of every grid row (prefix hashes, O(R · C)).
    //  2. Treat each column of those window hashes as a "string" and hash every
    //     height-r window vertically (O(R · C) again).
    //  3. Compare each 2-D hash with the pattern's hash; on a hit, verify the
    //     block for real so a hash collision can never produce a wrong YES.
    // O(R · C) expected time, O(R · C) space for the row-window hashes.
    public string GridSearchRollingHash(string[] G, string[] P)
    {
        int R = G.Length, C = G[0].Length, r = P.Length, c = P[0].Length;
        if (r > R || c > C)
            return "NO";

        long[] powH = Powers(BaseH, c);              // BaseH^c, for removing a char
        long[] powV = Powers(BaseV, r);              // BaseV^r, for removing a row

        // Step 1: rowHash[i][j] = hash of G[i][j .. j + c - 1].
        int windows = C - c + 1;
        var rowHash = new long[R][];
        for (int i = 0; i < R; i++)
        {
            long[] prefix = PrefixHashes(G[i]);
            rowHash[i] = new long[windows];
            for (int j = 0; j < windows; j++)
                rowHash[i][j] = Mod(prefix[j + c] - prefix[j] * powH[c]);
        }

        // Pattern hash, built the same two-level way.
        long target = 0;
        foreach (string row in P)
            target = (target * BaseV + PrefixHashes(row)[c]) % Modulus;

        // Step 2: slide an r-tall window down each column of window hashes.
        for (int j = 0; j < windows; j++)
        {
            long h = 0;
            for (int i = 0; i < R; i++)
            {
                h = (h * BaseV + rowHash[i][j]) % Modulus;          // add row i
                if (i >= r)
                    h = Mod(h - rowHash[i - r][j] * powV[r]);       // drop row i - r

                int top = i - r + 1;
                if (top >= 0 && h == target && MatchesAt(G, P, top, j))
                    return "YES";
            }
        }
        return "NO";
    }

    private const long Modulus = 1_000_000_007;
    private const long BaseH = 131;                  // horizontal (within a row)
    private const long BaseV = 137;                  // vertical (across rows)

    // prefix[k] = hash of s[0 .. k - 1]; digits map to 1..10 so '0' isn't "nothing".
    private static long[] PrefixHashes(string s)
    {
        var prefix = new long[s.Length + 1];
        for (int k = 0; k < s.Length; k++)
            prefix[k + 1] = (prefix[k] * BaseH + (s[k] - '0' + 1)) % Modulus;
        return prefix;
    }

    private static long[] Powers(long b, int count)
    {
        var pow = new long[count + 1];
        pow[0] = 1;
        for (int k = 1; k <= count; k++)
            pow[k] = pow[k - 1] * b % Modulus;
        return pow;
    }

    private static long Mod(long x) => ((x % Modulus) + Modulus) % Modulus;

    private static bool MatchesAt(string[] G, string[] P, int top, int left)
    {
        for (int k = 0; k < P.Length; k++)
        {
            if (string.CompareOrdinal(G[top + k], left, P[k], 0, P[k].Length) != 0)
                return false;
        }
        return true;
    }
}
