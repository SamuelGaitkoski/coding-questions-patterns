namespace CodingPatterns.HackerRank.Math.DayOfTheProgrammer;

// HackerRank samples, the 1918 transition, century years under both calendars,
// and a cross-check of both approaches for every year 1700..2700.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int Year, string Expected)[]
        {
            (2017, "13.09.2017"),
            (2016, "12.09.2016"),
            (1800, "12.09.1800"),     // Julian: 1800 divisible by 4 -> leap
            (1918, "26.09.1918"),     // transition year
            (1900, "12.09.1900"),     // still Julian -> leap
            (2100, "13.09.2100"),     // Gregorian century -> not leap
            (2000, "12.09.2000"),     // Gregorian, divisible by 400 -> leap
        };

        bool allPassed = true;
        foreach (var (year, expected) in cases)
        {
            string months = solution.DayOfProgrammerMonths(year);
            string formula = solution.DayOfProgrammerFormula(year);
            bool pass = months == expected && formula == expected;
            allPassed &= pass;
            Console.WriteLine($"{year} -> {formula} (months {months}) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = Enumerable.Range(1700, 1001).All(y => solution.DayOfProgrammerMonths(y) == solution.DayOfProgrammerFormula(y));
        allPassed &= sweepPassed;
        Console.WriteLine($"Years 1700..2700 cross-check {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
