namespace CodingPatterns.HackerRank.Sorting.BigSorting;

// Both HackerRank samples, a case where plain string sorting goes wrong, and a
// randomized cross-check including long numbers.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string[] Input, string[] Expected)[]
        {
            (new[] { "31415926535897932384626433832795", "1", "3", "10", "3", "5" },
             new[] { "1", "3", "3", "5", "10", "31415926535897932384626433832795" }),
            (new[] { "1", "2", "100", "12303479849857341718340192371", "3084193741082937", "3084193741082938", "111", "200" },
             new[] { "1", "2", "100", "111", "200", "3084193741082937", "3084193741082938", "12303479849857341718340192371" }),
            (new[] { "9", "10" }, new[] { "9", "10" }),   // lexicographic order would say "10" < "9"
        };

        bool allPassed = true;
        foreach (var (input, expected) in cases)
        {
            string[] parsed = solution.BigSortingParse(input);
            string[] byLength = solution.BigSortingByLength(input);
            bool pass = parsed.SequenceEqual(expected) && byLength.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"[{string.Join(" ", input.Select(Short))}] -> [{string.Join(" ", byLength.Select(Short))}] {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(139);
        bool randomPassed = true;
        for (int t = 0; t < 300; t++)
        {
            string[] input = Enumerable.Range(0, rng.Next(1, 15)).Select(_ =>
            {
                int len = rng.Next(1, 40);
                return (char)('1' + rng.Next(9)) + new string(Enumerable.Range(1, len - 1).Select(_ => (char)('0' + rng.Next(10))).ToArray());
            }).ToArray();
            randomPassed &= solution.BigSortingParse(input).SequenceEqual(solution.BigSortingByLength(input));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"300 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }

    private static string Short(string s) => s.Length <= 12 ? s : s[..5] + "…" + s[^4..];
}
