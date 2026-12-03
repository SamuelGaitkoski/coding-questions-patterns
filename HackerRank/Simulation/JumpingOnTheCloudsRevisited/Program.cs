namespace CodingPatterns.HackerRank.Simulation.JumpingOnTheCloudsRevisited;

// HackerRank sample, k = n (one jump straight back), thundercloud on 0, a k that
// doesn't divide n (gcd < k), and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] C, int K, int Expected)[]
        {
            (new[] { 0, 0, 1, 0, 0, 1, 1, 0 }, 2, 92),
            (new[] { 0, 0, 0, 0 }, 4, 99),               // one jump, lands on 0
            (new[] { 1, 0, 0, 0 }, 2, 96),               // cloud 0 is a thundercloud
            (new[] { 0, 1, 0, 0, 1, 0 }, 4, 95),         // gcd(6,4)=2: visits 4 (thunder), 2, 0
        };

        bool allPassed = true;
        foreach (var (c, k, expected) in cases)
        {
            int sim = solution.JumpingOnCloudsSimulate(c, k);
            int gcd = solution.JumpingOnCloudsGcd(c, k);
            bool pass = sim == expected && gcd == expected;
            allPassed &= pass;
            Console.WriteLine($"c=[{string.Join(",", c)}] k={k} simulate={sim} gcd={gcd} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(193);
        bool randomPassed = true;
        for (int t = 0; t < 2000; t++)
        {
            int n = rng.Next(2, 30), k = rng.Next(1, n + 1);
            int[] c = Enumerable.Range(0, n).Select(_ => rng.Next(4) == 0 ? 1 : 0).ToArray();
            randomPassed &= solution.JumpingOnCloudsSimulate(c, k) == solution.JumpingOnCloudsGcd(c, k);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"2000 random cross-checks (any k) {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
