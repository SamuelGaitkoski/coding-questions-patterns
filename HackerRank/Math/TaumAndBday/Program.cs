namespace CodingPatterns.HackerRank.Math.TaumAndBday;

// All five HackerRank sample cases plus a maximum-size case needing 64 bits.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (long B, long W, long Bc, long Wc, long Z, long Expected)[]
        {
            (10, 10, 1, 1, 1, 20),
            (5, 9, 2, 3, 4, 37),
            (3, 6, 9, 1, 1, 12),       // black bought as white + recolour
            (7, 7, 4, 2, 1, 35),
            (3, 3, 1, 9, 2, 12),       // white bought as black + recolour
            (1_000_000_000, 1_000_000_000, 1_000_000_000, 1_000_000_000, 1, 2_000_000_000_000_000_000),
        };

        bool allPassed = true;
        foreach (var (b, w, bc, wc, z, expected) in cases)
        {
            long actual = solution.TaumBday(b, w, bc, wc, z);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"b={b} w={w} bc={bc} wc={wc} z={z} -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
