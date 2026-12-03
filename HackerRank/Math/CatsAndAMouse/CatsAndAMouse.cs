namespace CodingPatterns.HackerRank.Math.CatsAndAMouse;

// HackerRank — Cats and a Mouse
// Cat A at x and cat B at y run toward mouse C at z at the same speed. Return
// "Cat A" or "Cat B" for whoever arrives first, or "Mouse C" on a tie (the cats
// fight and the mouse escapes).
public class Solution
{
    // Single approach: equal speeds mean arrival order is just distance order.
    // O(1) time, O(1) space.
    public string CatAndMouse(int x, int y, int z)
    {
        int distanceA = System.Math.Abs(x - z);
        int distanceB = System.Math.Abs(y - z);

        if (distanceA < distanceB) return "Cat A";
        if (distanceB < distanceA) return "Cat B";
        return "Mouse C";
    }
}
