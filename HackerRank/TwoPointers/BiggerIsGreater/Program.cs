namespace CodingPatterns.HackerRank.TwoPointers.BiggerIsGreater;

// Both HackerRank sample sets, a single letter, plus a randomized cross-check.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (string Input, string Expected)[]
        {
            ("ab", "ba"), ("bb", "no answer"), ("hefg", "hegf"), ("dhck", "dhkc"), ("dkhc", "hcdk"),
            ("lmno", "lmon"), ("dcba", "no answer"), ("dcbb", "no answer"), ("abdc", "acbd"),
            ("abcd", "abdc"), ("fedcbabcd", "fedcbabdc"),
            ("a", "no answer"),
        };

        bool allPassed = true;
        foreach (var (input, expected) in cases)
        {
            string basic = solution.BiggerIsGreaterSuffixSort(input);
            string fast = solution.BiggerIsGreaterNextPermutation(input);
            bool pass = basic == expected && fast == expected;
            allPassed &= pass;
            Console.WriteLine($"{input} -> {fast} (suffixSort {basic}) {(pass ? "PASS" : "FAIL")}");
        }

        var rng = new Random(11);
        bool randomPassed = true;
        for (int t = 0; t < 1000; t++)
        {
            string w = new string(Enumerable.Range(0, rng.Next(1, 9)).Select(_ => (char)('a' + rng.Next(0, 4))).ToArray());
            randomPassed &= solution.BiggerIsGreaterSuffixSort(w) == solution.BiggerIsGreaterNextPermutation(w);
        }
        allPassed &= randomPassed;
        Console.WriteLine($"1000 random cross-checks {(randomPassed ? "PASS" : "FAIL")}");

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
