namespace CodingPatterns.HackerRank.BitManipulation.AcmIcpcTeam;

// HackerRank sample, two people, topic counts across a 64-bit word boundary,
// and a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string[] Topic, int[] Expected)[]
        {
            (new[] { "10101", "11100", "11010", "00101" }, new[] { 5, 2 }),
            (new[] { "10101", "11110", "00010" }, new[] { 5, 1 }),
            (new[] { "000", "000" }, new[] { 0, 1 }),
            (new[] { new string('1', 70), new string('0', 70), "1" + new string('0', 69) }, new[] { 70, 2 }),
        };

        bool allPassed = true;
        foreach (var (topic, expected) in cases)
        {
            int[] strings = solution.AcmTeamStrings(topic);
            int[] bitsets = solution.AcmTeamBitsets(topic);
            bool pass = strings.SequenceEqual(expected) && bitsets.SequenceEqual(expected);
            allPassed &= pass;
            Console.WriteLine($"{topic.Length} people x {topic[0].Length} topics -> [{string.Join(",", bitsets)}] (strings [{string.Join(",", strings)}]) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(181);
        bool randomPassed = true;
        for (int t = 0; t < 300; t++)
        {
            int n = rng.Next(2, 12), m = rng.Next(1, 200);
            string[] topic = Enumerable.Range(0, n)
                .Select(_ => new string(Enumerable.Range(0, m).Select(_ => rng.Next(4) == 0 ? '1' : '0').ToArray()))
                .ToArray();
            randomPassed &= solution.AcmTeamStrings(topic).SequenceEqual(solution.AcmTeamBitsets(topic));
        }
        allPassed &= randomPassed;
        Console.WriteLine($"300 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
