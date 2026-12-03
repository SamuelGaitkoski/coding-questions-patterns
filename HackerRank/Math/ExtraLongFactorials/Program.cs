namespace CodingPatterns.HackerRank.Math.ExtraLongFactorials;

// Small values, the HackerRank sample (25), 30 (limb padding) and a cross-check
// of the hand-rolled version against BigInteger for every n in 1..100.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int N, string Expected)[]
        {
            (1, "1"),
            (5, "120"),
            (20, "2432902008176640000"),                     // still fits in a long
            (25, "15511210043330985984000000"),              // HackerRank sample
            (30, "265252859812191058636308480000000"),
        };

        bool allPassed = true;
        foreach (var (n, expected) in cases)
        {
            string big = solution.ExtraLongFactorialsBigInteger(n);
            string limbs = solution.ExtraLongFactorialsLimbs(n);
            bool pass = big == expected && limbs == expected;
            allPassed &= pass;
            Console.WriteLine($"{n}! = {limbs} {(pass ? "PASS" : "FAIL")}");
        }

        bool crossPassed = Enumerable.Range(1, 100)
            .All(n => solution.ExtraLongFactorialsBigInteger(n) == solution.ExtraLongFactorialsLimbs(n));
        allPassed &= crossPassed;
        Console.WriteLine($"1..100 limbs vs BigInteger {(crossPassed ? "PASS" : "FAIL")}");
        Console.WriteLine($"100! has {solution.ExtraLongFactorialsLimbs(100).Length} digits");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
