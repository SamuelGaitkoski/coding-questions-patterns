namespace CodingPatterns.HackerRank.Simulation.CountingValleys;

// HackerRank samples, mountains only, and several separate valleys.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string Path, int Expected)[]
        {
            ("UDDDUDUU", 1),
            ("DDUUDDUDUUUD", 2),
            ("UUDD", 0),            // a mountain is not a valley
            ("DUDUDU", 3),
            ("DDDUUU", 1),          // one deep valley
        };

        bool allPassed = true;
        foreach (var (path, expected) in cases)
        {
            int actual = solution.CountingValleys(path.Length, path);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"{path,-14} -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
