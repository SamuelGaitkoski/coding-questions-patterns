namespace CodingPatterns.HackerRank.Math.LisasWorkbook;

// HackerRank — Lisa's Workbook
// Chapter i has arr[i] problems numbered from 1. Each page holds up to k
// problems, and every chapter starts on a new page; pages are numbered from 1
// across the book. A problem is "special" if its number equals its page number.
// Return how many special problems there are.
public class Solution
{
    // Basic: lay out every problem one by one, tracking the page it lands on.
    // O(total problems) time, O(1) space.
    public int WorkbookPerProblem(int n, int k, int[] arr)
    {
        int page = 0, special = 0;
        for (int chapter = 0; chapter < n; chapter++)
        {
            for (int problem = 1; problem <= arr[chapter]; problem++)
            {
                if ((problem - 1) % k == 0)
                    page++;                         // first problem on a new page
                if (problem == page)
                    special++;
            }
        }
        return special;
    }

    // Optimal: reason per page instead of per problem. A page holds the
    // consecutive problems [first, last]; it contributes one special problem iff
    // the page number falls in that range. O(total pages) time, O(1) space —
    // up to k times fewer steps.
    public int WorkbookPerPage(int n, int k, int[] arr)
    {
        int page = 0, special = 0;
        for (int chapter = 0; chapter < n; chapter++)
        {
            for (int first = 1; first <= arr[chapter]; first += k)
            {
                page++;
                int last = System.Math.Min(first + k - 1, arr[chapter]);
                if (first <= page && page <= last)
                    special++;
            }
        }
        return special;
    }
}
