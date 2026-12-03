namespace CodingPatterns.HackerRank.Math.GradingStudents;

// HackerRank — Grading Students
// Round each grade up to the next multiple of 5 if the gap is less than 3 —
// except grades below 38, which are failing and never rounded.
public class Solution
{
    // Single approach: per grade, the next multiple of 5 is grade + (5 - grade % 5)
    // when grade isn't already one. O(n) time, O(n) space for the output.
    public int[] GradingStudents(int[] grades) =>
        grades.Select(Round).ToArray();

    private static int Round(int grade)
    {
        if (grade < 38)
            return grade;                         // failing: left untouched

        int gap = (5 - grade % 5) % 5;            // 0 when already a multiple of 5
        return gap < 3 ? grade + gap : grade;
    }
}
