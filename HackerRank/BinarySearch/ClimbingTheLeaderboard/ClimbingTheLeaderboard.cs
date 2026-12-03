namespace CodingPatterns.HackerRank.BinarySearch.ClimbingTheLeaderboard;

using System.Collections.Generic;

// HackerRank — Climbing the Leaderboard
// `ranked` holds leaderboard scores in descending order; ranking is dense
// (ties share a rank, the next score gets the next rank). `player` holds the
// player's scores in ascending order. After each game, return the player's rank.
// Secondary pattern: Two Pointers (the O(n + m) walk).
public class Solution
{
    // Basic: dedupe the board, then for every game count how many distinct scores
    // beat the player's score. O(n · m) time, O(n) space.
    public int[] ClimbingLeaderboardBruteForce(int[] ranked, int[] player)
    {
        List<int> board = DistinctDescending(ranked);
        var result = new int[player.Length];

        for (int g = 0; g < player.Length; g++)
        {
            int better = 0;
            foreach (int score in board)
            {
                if (score > player[g])
                    better++;
            }
            result[g] = better + 1;
        }
        return result;
    }

    // Better: the deduped board is sorted, so binary search for the first score
    // the player ties or beats; its index is the number of scores above them.
    // Does not rely on `player` being sorted. O(n + m log n) time, O(n) space.
    public int[] ClimbingLeaderboardBinarySearch(int[] ranked, int[] player)
    {
        List<int> board = DistinctDescending(ranked);
        var result = new int[player.Length];

        for (int g = 0; g < player.Length; g++)
        {
            // Lower bound on a descending list: first index with board[i] <= score.
            int lo = 0, hi = board.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (board[mid] > player[g])
                    lo = mid + 1;
                else
                    hi = mid;
            }
            result[g] = lo + 1;
        }
        return result;
    }

    // Optimal: the player's scores only go up, so their rank only goes up. Walk a
    // single pointer from the bottom of the board towards the top and never move
    // it back. O(n + m) time, O(n) space.
    public int[] ClimbingLeaderboardTwoPointers(int[] ranked, int[] player)
    {
        List<int> board = DistinctDescending(ranked);
        var result = new int[player.Length];

        int i = board.Count - 1;                    // lowest distinct score
        for (int g = 0; g < player.Length; g++)
        {
            // Skip every board score the player now ties or beats.
            while (i >= 0 && board[i] <= player[g])
                i--;
            // board[0..i] are strictly better, so the rank is (i + 1) + 1.
            result[g] = i + 2;
        }
        return result;
    }

    // Dense ranking means duplicate scores are a single rung on the ladder.
    private static List<int> DistinctDescending(int[] ranked)
    {
        var board = new List<int>(ranked.Length);
        foreach (int score in ranked)
        {
            if (board.Count == 0 || board[^1] != score)
                board.Add(score);
        }
        return board;
    }
}
