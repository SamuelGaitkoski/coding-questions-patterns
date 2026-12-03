namespace CodingPatterns.HackerRank.Simulation.AngryProfessor;

// HackerRank — Angry Professor
// a[i] is student i's arrival time relative to the start (<= 0 means on time).
// The class is cancelled if fewer than k students are on time. Return "YES" if
// it's cancelled, otherwise "NO".
public class Solution
{
    // Single approach: count on-time arrivals, stopping as soon as k is reached
    // (the class is safe, no need to look further). O(n) time worst case, O(1) space.
    public string AngryProfessor(int k, int[] a)
    {
        int onTime = 0;
        foreach (int arrival in a)
        {
            if (arrival <= 0 && ++onTime >= k)
                return "NO";                      // enough students: class goes ahead
        }
        return "YES";
    }
}
