namespace CodingPatterns.HackerRank.Simulation.JumpingOnTheCloudsRevisited;

// HackerRank — Jumping on the Clouds: Revisited
// n clouds in a circle; c[i] = 1 marks a thundercloud. Starting at cloud 0 with
// 100 energy, jump k clouds clockwise repeatedly until back on cloud 0. Each
// jump costs 1 energy, plus 2 more when landing on a thundercloud. Return the
// remaining energy.
// Secondary pattern: Math (cyclic groups / gcd).
public class Solution
{
    // Basic: simulate the jumps with modular arithmetic until we return to 0.
    // O(n / gcd(n, k)) jumps, O(1) space.
    public int JumpingOnCloudsSimulate(int[] c, int k)
    {
        int n = c.Length, energy = 100, position = 0;
        do
        {
            position = (position + k) % n;
            energy -= 1 + 2 * c[position];
        } while (position != 0);
        return energy;
    }

    // Math view: the clouds visited are exactly the multiples of g = gcd(n, k),
    // each once, and the trip takes n / g jumps. So the energy is
    // 100 - n/g - 2 · (thunderclouds at multiples of g), with no position
    // tracking. Same O(n / g) work, but it explains the loop's length and
    // handles any k (HackerRank's n % k == 0 is just the case g = k).
    public int JumpingOnCloudsGcd(int[] c, int k)
    {
        int n = c.Length;
        int g = Gcd(n, k);

        int thunder = 0;
        for (int i = 0; i < n; i += g)
            thunder += c[i];

        return 100 - n / g - 2 * thunder;
    }

    private static int Gcd(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        return a;
    }
}
