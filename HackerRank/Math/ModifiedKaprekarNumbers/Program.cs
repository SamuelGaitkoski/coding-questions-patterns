namespace CodingPatterns.HackerRank.Math.ModifiedKaprekarNumbers;

// HackerRank sample, a range with none (INVALID RANGE), the full range, and
// a cross-check of both approaches over 1..100000.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int P, int Q, int[] Expected)[]
        {
            (1, 100, new[] { 1, 9, 45, 55, 99 }),
            (100, 300, new[] { 297 }),                         // 297^2 = 88209 -> 88 + 209
            (2, 8, Array.Empty<int>()),                        // prints INVALID RANGE
            (1, 100_000, new[] { 1, 9, 45, 55, 99, 297, 703, 999, 2223, 2728, 4950, 5050,
                                 7272, 7777, 9999, 17344, 22222, 77778, 82656, 95121, 99999 }),
        };

        bool allPassed = true;
        foreach (var (p, q, expected) in cases)
        {
            int[] strings = solution.KaprekarNumbersStrings(p, q);
            int[] arithmetic = solution.KaprekarNumbersArithmetic(p, q);
            bool pass = strings.SequenceEqual(expected) && arithmetic.SequenceEqual(expected);
            allPassed &= pass;
            string shown = arithmetic.Length == 0 ? "INVALID RANGE" : string.Join(" ", arithmetic);
            Console.WriteLine($"[{p}, {q}] -> {shown} {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(107);
        bool randomPassed = true;
        for (int t = 0; t < 300; t++)
        {
            int p = rng.Next(1, 100_000), q = rng.Next(p, 100_001);
            randomPassed &= solution.KaprekarNumbersStrings(p, q).SequenceEqual(solution.KaprekarNumbersArithmetic(p, q));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"300 random sub-range cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
