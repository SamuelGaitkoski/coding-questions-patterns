namespace CodingPatterns.HackerRank.Math.DayOfTheProgrammer;

// HackerRank — Day of the Programmer
// Return the date of the 256th day of `year` (1700..2700) as "dd.mm.yyyy" under
// Russia's calendar: Julian until 1917 (leap = divisible by 4), Gregorian from
// 1919 (leap = by 4 and not 100, or by 400), and in 1918 February 14 followed
// January 31 (Feb 1–13 were skipped).
public class Solution
{
    // Basic: subtract month lengths from 256 until the remainder fits in a month.
    // February's length encodes all the calendar rules. O(12) time, O(1) space.
    public string DayOfProgrammerMonths(int year)
    {
        int[] monthDays = { 31, FebruaryDays(year), 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        int day = 256, month = 0;
        while (day > monthDays[month])
        {
            day -= monthDays[month];
            month++;
        }
        return $"{day:D2}.{month + 1:D2}.{year}";
    }

    // Optimal: January..August is 215 days plus February. 256 - 215 - 28 = 13, so
    // a common year lands on 13.09; one extra February day (leap year) moves it to
    // 12.09; 1918's 15-day February pushes it to 26.09. O(1) time, O(1) space.
    public string DayOfProgrammerFormula(int year)
    {
        if (year == 1918)
            return "26.09.1918";
        return IsLeap(year) ? $"12.09.{year}" : $"13.09.{year}";
    }

    private static int FebruaryDays(int year) =>
        year == 1918 ? 28 - 13 : IsLeap(year) ? 29 : 28;

    private static bool IsLeap(int year) =>
        year < 1918
            ? year % 4 == 0                                         // Julian
            : year % 400 == 0 || (year % 4 == 0 && year % 100 != 0); // Gregorian
}
