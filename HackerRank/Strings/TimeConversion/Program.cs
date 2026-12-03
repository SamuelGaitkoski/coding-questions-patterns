namespace CodingPatterns.HackerRank.Strings.TimeConversion;

// HackerRank samples, midnight, noon, and an exhaustive check of both
// approaches over every second of the day.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string Input, string Expected)[]
        {
            ("07:05:45PM", "19:05:45"),
            ("12:01:00PM", "12:01:00"),     // noon hour stays 12
            ("12:01:00AM", "00:01:00"),     // midnight hour becomes 00
            ("12:00:00AM", "00:00:00"),
            ("11:59:59PM", "23:59:59"),
            ("01:00:00AM", "01:00:00"),
        };

        bool allPassed = true;
        foreach (var (input, expected) in cases)
        {
            string viaDateTime = solution.TimeConversionDateTime(input);
            string viaArithmetic = solution.TimeConversionArithmetic(input);
            bool pass = viaDateTime == expected && viaArithmetic == expected;
            allPassed &= pass;
            Console.WriteLine($"{input} -> {viaArithmetic} (dateTime {viaDateTime}) {(pass ? "PASS" : "FAIL")}");
        }

        bool sweepPassed = true;
        for (int second = 0; second < 24 * 3600; second++)
        {
            int h = second / 3600, m = second / 60 % 60, sec = second % 60;
            int h12 = h % 12 == 0 ? 12 : h % 12;
            string input = $"{h12:D2}:{m:D2}:{sec:D2}{(h < 12 ? "AM" : "PM")}";
            string expected = $"{h:D2}:{m:D2}:{sec:D2}";
            sweepPassed &= solution.TimeConversionArithmetic(input) == expected
                        && solution.TimeConversionDateTime(input) == expected;
        }
        allPassed &= sweepPassed;
        Console.WriteLine($"All 86,400 seconds of the day {(sweepPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
