namespace CodingPatterns.HackerRank.Strings.Encryption;

// HackerRank samples (incl. the long statement example with spaces), a perfect
// square length and a single character.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string Input, string Expected)[]
        {
            ("haveaniceday", "hae and via ecy"),
            ("feedthedog", "fto ehg ee dd"),
            ("chillout", "clu hlt io"),
            ("if man was meant to stay on the ground god would have given us roots",
             "imtgdvs fearwer mayoogo anouuio ntnnlvt wttddes aohghn sseoau"),
            ("abcdefghi", "adg beh cfi"),   // L = 9: 3 x 3 exactly
            ("a", "a"),
        };

        bool allPassed = true;
        foreach (var (input, expected) in cases)
        {
            string grid = solution.EncryptionGrid(input);
            string stride = solution.EncryptionStride(input);
            bool pass = grid == expected && stride == expected;
            allPassed &= pass;
            Console.WriteLine($"\"{input}\" -> \"{stride}\" (grid \"{grid}\") {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
