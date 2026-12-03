namespace CodingPatterns.HackerRank.Strings.TimeConversion;

using System.Globalization;

// HackerRank — Time Conversion
// Convert a 12-hour time "hh:mm:ssAM" / "hh:mm:ssPM" to 24-hour "HH:mm:ss".
// Midnight is 12:00:00AM -> 00:00:00; noon is 12:00:00PM -> 12:00:00.
public class Solution
{
    // Basic: let the framework parse and format it. Correct, but it pulls in
    // the date/time machinery for a fixed-format string, and needs an explicit
    // culture so AM/PM designators parse the same on every machine.
    // O(1) time (fixed-length input), O(1) space.
    public string TimeConversionDateTime(string s) =>
        DateTime.ParseExact(s, "hh:mm:sstt", CultureInfo.InvariantCulture)
                .ToString("HH:mm:ss", CultureInfo.InvariantCulture);

    // Better: the format is fixed, so only the hour changes. Map it with
    // modulo: hour % 12 turns 12 into 0, then PM adds 12. Minutes and seconds
    // pass through untouched. No parsing library, no culture dependence.
    // O(1) time, O(1) space.
    public string TimeConversionArithmetic(string s)
    {
        int hour = (s[0] - '0') * 10 + (s[1] - '0');
        bool pm = s[8] == 'P';

        int hour24 = hour % 12 + (pm ? 12 : 0);
        return $"{hour24:D2}{s.Substring(2, 6)}";        // ":mm:ss"
    }
}
