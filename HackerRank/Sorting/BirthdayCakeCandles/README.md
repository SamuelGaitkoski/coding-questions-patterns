# Birthday Cake Candles

- **Link:** <https://www.hackerrank.com/challenges/birthday-cake-candles/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Sorting (and why it isn't needed)

## The problem in my own words

A child can only blow out the tallest candles. Given all candle heights, count
how many are the tallest.

## First-attempt notes

Sort descending and count the run of candles equal to the first one. Or two
passes: `Max()`, then count matches. Both work. The sort is overkill since only
the top value matters, and two passes read the data twice.

## Key insight that unlocked it

The maximum and its multiplicity can be maintained **together in one pass**:
a taller candle resets the count to 1, and an equal one increments it. This
"running max with count" pattern shows up all the time (mode tracking, ties in
leaderboards, …).

## Approach(es)

### Basic — `BirthdayCakeCandlesSort`

`OrderByDescending`, then count leading elements equal to `sorted[0]`.

### Optimal — `BirthdayCakeCandlesOnePass`

`tallest` and `count`; `h > tallest` → `(h, 1)`, `h == tallest` → `count++`.

## Complexity

| Approach | Time       | Space |
| -------- | ---------- | ----- |
| Sort     | O(n log n) | O(n)  |
| One pass | O(n)       | O(1)  |

## What tripped me up

- Starting `tallest` at `0` would be fine for HackerRank's positive heights, but
  `int.MinValue` makes the method correct for any input.

## Run it

```bash
cd HackerRank/Sorting/BirthdayCakeCandles
dotnet run
```
