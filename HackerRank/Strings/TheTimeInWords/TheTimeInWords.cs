namespace CodingPatterns.HackerRank.Strings.TheTimeInWords;

// HackerRank — The Time in Words
// Given h (1..12) and m (0..59), spell the time out:
//   5:00 "five o' clock"           5:01 "one minute past five"
//   5:10 "ten minutes past five"   5:15 "quarter past five"
//   5:30 "half past five"          5:40 "twenty minutes to six"
//   5:45 "quarter to six"          5:47 "thirteen minutes to six"
public class Solution
{
    // Basic: a lookup table with a word for every number 1..29 and an explicit
    // branch for each case. Easy to read; the price is a 30-entry hand-written
    // table and repeated logic for "past" and "to". O(1) time and space.
    public string TimeInWordsTable(int h, int m)
    {
        string[] words =
        {
            "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
            "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen",
            "eighteen", "nineteen", "twenty", "twenty one", "twenty two", "twenty three",
            "twenty four", "twenty five", "twenty six", "twenty seven", "twenty eight", "twenty nine",
        };
        string nextHour = words[h % 12 + 1];

        if (m == 0) return $"{words[h]} o' clock";
        if (m == 1) return $"one minute past {words[h]}";
        if (m == 15) return $"quarter past {words[h]}";
        if (m < 30) return $"{words[m]} minutes past {words[h]}";
        if (m == 30) return $"half past {words[h]}";
        if (m == 45) return $"quarter to {nextHour}";
        if (m == 59) return $"one minute to {nextHour}";
        return $"{words[60 - m]} minutes to {nextHour}";
    }

    // Better: notice the symmetry — "to" is just "past" measured from the next
    // hour (m' = 60 - m). Fold both halves into one phrase builder and compose
    // number words from small tables (ones / teens / tens) instead of listing
    // them all. O(1) time and space.
    public string TimeInWordsComposed(int h, int m)
    {
        if (m == 0)
            return $"{NumberToWords(h)} o' clock";
        if (m == 30)
            return $"half past {NumberToWords(h)}";

        bool past = m < 30;
        int minutes = past ? m : 60 - m;
        int hour = past ? h : h % 12 + 1;           // 12:40 -> "... to one"

        string amount = minutes switch
        {
            15 => "quarter",
            1 => "one minute",
            _ => $"{NumberToWords(minutes)} minutes",
        };
        return $"{amount} {(past ? "past" : "to")} {NumberToWords(hour)}";
    }

    private static readonly string[] Ones =
        { "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

    private static readonly string[] Teens =
        { "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };

    // 1..29 is all that's needed (minutes fold to <= 29, hours <= 12).
    private static string NumberToWords(int n) => n switch
    {
        < 10 => Ones[n],
        < 20 => Teens[n - 10],
        20 => "twenty",
        _ => $"twenty {Ones[n - 20]}",
    };
}
