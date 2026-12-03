namespace CodingPatterns.HackerRank.Simulation.CountingValleys;

// HackerRank — Counting Valleys
// A hike is a string of 'U' (up) and 'D' (down) steps starting and ending at sea
// level. A valley is a stretch below sea level, from a step down off sea level
// until a step back up to it. Return the number of valleys.
public class Solution
{
    // Single approach: track altitude; each time a 'U' step brings us back up to
    // exactly 0, we've just finished a valley. Counting exits (rather than
    // entries) needs no extra state. O(n) time, O(1) space.
    public int CountingValleys(int steps, string path)
    {
        int altitude = 0, valleys = 0;
        foreach (char step in path)
        {
            altitude += step == 'U' ? 1 : -1;
            if (step == 'U' && altitude == 0)
                valleys++;
        }
        return valleys;
    }
}
