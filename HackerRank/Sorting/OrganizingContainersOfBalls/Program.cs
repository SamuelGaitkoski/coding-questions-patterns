namespace CodingPatterns.HackerRank.Sorting.OrganizingContainersOfBalls;

// HackerRank samples 0 and 1, a 1x1 board and a large-value case that needs long sums.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[][] Container, string Expected)[]
        {
            (new[] { new[] { 1, 1 }, new[] { 1, 1 } }, "Possible"),
            (new[] { new[] { 0, 2 }, new[] { 1, 1 } }, "Impossible"),
            (new[] { new[] { 1, 3, 1 }, new[] { 2, 1, 2 }, new[] { 3, 3, 3 } }, "Impossible"),
            (new[] { new[] { 0, 2, 1 }, new[] { 1, 1, 1 }, new[] { 2, 0, 0 } }, "Possible"),
            (new[] { new[] { 5 } }, "Possible"),
            (new[] { new[] { 1_000_000_000, 1_000_000_000 }, new[] { 1_000_000_000, 1_000_000_000 } }, "Possible"),
        };

        bool allPassed = true;
        foreach (var (container, expected) in cases)
        {
            string sorted = solution.OrganizingContainersSort(container);
            string hashed = solution.OrganizingContainersHashMap(container);
            bool pass = sorted == expected && hashed == expected;
            allPassed &= pass;

            string label = string.Join(" / ", container.Select(row => string.Join(" ", row)));
            Console.WriteLine($"[{label}] sort={sorted} hashMap={hashed} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
