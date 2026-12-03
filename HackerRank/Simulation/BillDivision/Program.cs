namespace CodingPatterns.HackerRank.Simulation.BillDivision;

// Both HackerRank samples plus the excluded item at either end of the bill.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int[] Bill, int K, int Charged, string Expected)[]
        {
            (new[] { 3, 10, 2, 9 }, 1, 12, "5"),
            (new[] { 3, 10, 2, 9 }, 1, 7, "Bon Appetit"),
            (new[] { 8, 2, 4 }, 0, 3, "Bon Appetit"),     // excluded item first
            (new[] { 2, 4, 6 }, 2, 6, "3"),               // excluded item last
        };

        bool allPassed = true;
        foreach (var (bill, k, charged, expected) in cases)
        {
            string actual = solution.BonAppetit(bill, k, charged);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"bill=[{string.Join(",", bill)}] k={k} charged={charged} -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
