namespace CodingPatterns.HackerRank.HashMap.HappyLadybugs;

// HackerRank — Happy Ladybugs
// b is a board of ladybug colours ('A'..'Z') and empty cells ('_'). A ladybug is
// happy if a neighbour has the same colour. Any ladybug can be moved to any
// empty cell, any number of times. Return "YES" if every ladybug can be made
// happy, else "NO".
public class Solution
{
    // Two cases:
    //  - No empty cell: nothing can move, so the board must already be happy.
    //  - At least one empty cell: bugs can be rearranged freely (the gap works
    //    like a spare slot), so it's possible iff no colour appears exactly once.

    // Basic: for each ladybug, count its colour by scanning the whole board.
    // O(n^2) time, O(1) space.
    public string HappyLadybugsRescan(string b)
    {
        if (!b.Contains('_'))
            return IsAlreadyHappy(b) ? "YES" : "NO";

        foreach (char c in b)
        {
            if (c != '_' && b.Count(x => x == c) == 1)
                return "NO";
        }
        return "YES";
    }

    // Optimal: one counting pass into a 26-slot array, then check the counts.
    // O(n) time, O(1) space.
    public string HappyLadybugsCount(string b)
    {
        var count = new int[26];
        bool hasEmpty = false;
        foreach (char c in b)
        {
            if (c == '_') hasEmpty = true;
            else count[c - 'A']++;
        }

        if (!hasEmpty)
            return IsAlreadyHappy(b) ? "YES" : "NO";

        foreach (int n in count)
        {
            if (n == 1)
                return "NO";
        }
        return "YES";
    }

    // Every bug must match the bug before or after it.
    private static bool IsAlreadyHappy(string b)
    {
        for (int i = 0; i < b.Length; i++)
        {
            bool left = i > 0 && b[i - 1] == b[i];
            bool right = i + 1 < b.Length && b[i + 1] == b[i];
            if (!left && !right)
                return false;
        }
        return true;
    }
}
