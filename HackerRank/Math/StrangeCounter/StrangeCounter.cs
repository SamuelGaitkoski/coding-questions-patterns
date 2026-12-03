namespace CodingPatterns.HackerRank.Math.StrangeCounter;

// HackerRank — Strange Counter
// At t = 1 the counter shows 3 and counts down by 1 each second. When it would
// pass 1, it restarts at twice the previous starting value (3, 6, 12, 24, …).
// Return the value shown at time t (t up to 10^12).
public class Solution
{
    // Basic: tick the clock one second at a time. O(t) time, O(1) space.
    public long StrangeCounterSimulate(long t)
    {
        long value = 3, cycleStart = 3;
        for (long time = 1; time < t; time++)
        {
            if (value == 1)
            {
                cycleStart *= 2;
                value = cycleStart;
            }
            else
            {
                value--;
            }
        }
        return value;
    }

    // Optimal: skip whole cycles. A cycle starting at value v lasts v seconds, so
    // jump from cycle to cycle until t falls inside one; then the value is how
    // far t is from that cycle's end. Cycle lengths double, so only O(log t)
    // jumps. O(log t) time, O(1) space.
    public long StrangeCounterCycles(long t)
    {
        long start = 1, length = 3;                 // cycle begins at time `start`, lasts `length`
        while (t >= start + length)
        {
            start += length;
            length *= 2;
        }
        return length - (t - start);
    }
}
