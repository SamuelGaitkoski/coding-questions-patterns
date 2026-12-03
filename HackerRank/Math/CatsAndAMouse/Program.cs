namespace CodingPatterns.HackerRank.Math.CatsAndAMouse;

// HackerRank samples, a tie from opposite sides, and a cat already on the mouse.
public static class Program
{
    public static int Main()
    {
        var solution = new Solution();

        var cases = new (int X, int Y, int Z, string Expected)[]
        {
            (1, 2, 3, "Cat B"),
            (1, 3, 2, "Mouse C"),     // both one step away, from opposite sides
            (2, 5, 4, "Cat B"),
            (5, 9, 5, "Cat A"),       // Cat A is already there
            (1, 9, 5, "Mouse C"),
        };

        bool allPassed = true;
        foreach (var (x, y, z, expected) in cases)
        {
            string actual = solution.CatAndMouse(x, y, z);
            bool pass = actual == expected;
            allPassed &= pass;
            Console.WriteLine($"x={x} y={y} z={z} -> {actual} (expected {expected}) {(pass ? "PASS" : "FAIL")}");
        }

        Console.WriteLine(allPassed ? "All cases passed ✅" : "Some cases failed ❌");
        return allPassed ? 0 : 1;
    }
}
