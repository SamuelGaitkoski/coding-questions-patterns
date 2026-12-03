namespace CodingPatterns.HackerRank.Math.GradingStudents;

// HackerRank sample plus every boundary: 37/38, gaps of 1, 2, 3, 4, multiples of 5.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        int[] grades = { 73, 67, 38, 33, 37, 39, 40, 84, 99, 100, 0 };
        int[] expected = { 75, 67, 40, 33, 37, 40, 40, 85, 100, 100, 0 };

        int[] actual = solution.GradingStudents(grades);
        bool allPassed = true;
        for (int i = 0; i < grades.Length; i++)
        {
            bool pass = actual[i] == expected[i];
            allPassed &= pass;
            Console.WriteLine($"{grades[i],3} -> {actual[i],3} (expected {expected[i]}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
