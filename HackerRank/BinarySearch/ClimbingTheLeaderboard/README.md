# Climbing the Leaderboard

- **Link:** <https://www.hackerrank.com/challenges/climbing-the-leaderboard/problem>
- **Source:** HackerRank (Medium, 20 pts)
- **Pattern:** Binary Search (secondary: Two Pointers)

## The problem in my own words

A leaderboard is given in descending order and uses **dense ranking**: equal
scores share a rank, and the next lower score gets the next rank (100, 100, 50 →
ranks 1, 1, 2). The player plays several games with scores in ascending order.
After each game, report the player's rank if they were inserted into the board.

## First-attempt notes

The direct reading is "insert the score, re-rank, read off the position" for
each game. With up to 2·10⁵ board entries and 2·10⁵ games that is about 4·10¹⁰
operations, which times out. Even counting "how many distinct scores beat me"
per game is O(n·m).

## Key insight that unlocked it

Two observations stack:

1. **Dedupe first.** With dense ranking, duplicates are one rung on the ladder.
   After removing them, rank = (number of distinct scores strictly above me) + 1.
2. That number is a **position in a sorted list**, so binary search finds it in
   O(log n). And because the player's scores only increase, the position only
   moves up, so a single pointer walking up from the bottom never needs to go
   back.

## Approach(es)

### Brute force — `ClimbingLeaderboardBruteForce`

Dedupe, then for each game count the distinct scores greater than it.

### Better — `ClimbingLeaderboardBinarySearch`

Dedupe, then lower-bound search on the descending list: the first index whose
score is `<=` the player's. That index is the count of better scores. This one
works even if the player's scores were **not** sorted.

### Optimal — `ClimbingLeaderboardTwoPointers`

Dedupe, start a pointer at the lowest distinct score, and for each game move it
up past every score the player now ties or beats. The pointer moves at most `n`
times in total over all games, so the whole thing is linear.

## Complexity

| Approach      | Time          | Space |
| ------------- | ------------- | ----- |
| Brute force   | O(n · m)      | O(n)  |
| Binary search | O(n + m log n)| O(n)  |
| Two pointers  | O(n + m)      | O(n)  |

## What tripped me up

- **Ties.** Matching a board score means *sharing* its rank, so the comparisons
  are `board[i] <= score` (skip it) and `board[mid] > score` (strictly better).
  An off-by-one here turns a tie into "one rank below".
- The board is **descending**, so the usual lower-bound template flips its
  comparison.
- Rank is `i + 2` in the pointer version: `i` is the last index still above the
  player, so `i + 1` scores beat them.

## Run it

```bash
cd HackerRank/BinarySearch/ClimbingTheLeaderboard
dotnet run
```
