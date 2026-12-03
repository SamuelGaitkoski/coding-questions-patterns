namespace CodingPatterns.HackerRank.Stack.SuperReducedString;

using System.Text;

// HackerRank — Super Reduced String
// Repeatedly delete any pair of adjacent equal letters. Return the final string,
// or "Empty String" if nothing is left.
// Secondary pattern: Strings.
public class Solution
{
    private const string Empty = "Empty String";

    // Basic: find the first adjacent equal pair, cut it out, and start over until
    // no pair remains. Each pass is O(n) and there can be n / 2 passes.
    // O(n^2) time, O(n) space.
    public string SuperReducedStringRescan(string s)
    {
        string current = s;
        bool removed = true;

        while (removed)
        {
            removed = false;
            for (int i = 0; i + 1 < current.Length; i++)
            {
                if (current[i] == current[i + 1])
                {
                    current = current.Remove(i, 2);
                    removed = true;
                    break;
                }
            }
        }
        return current.Length == 0 ? Empty : current;
    }

    // Optimal: a stack. Push letters one by one; if the incoming letter matches
    // the top, the two cancel (pop instead of push). A deletion can expose a new
    // pair, and the stack top is exactly the letter that becomes adjacent — so one
    // pass handles every cascade. A StringBuilder serves as the stack.
    // O(n) time, O(n) space.
    public string SuperReducedStringStack(string s)
    {
        var stack = new StringBuilder(s.Length);
        foreach (char ch in s)
        {
            if (stack.Length > 0 && stack[^1] == ch)
                stack.Length--;                    // pop: the pair cancels
            else
                stack.Append(ch);                  // push
        }
        return stack.Length == 0 ? Empty : stack.ToString();
    }
}
