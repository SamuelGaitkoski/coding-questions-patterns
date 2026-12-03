# Minimum Distances

- **Link:** <https://www.hackerrank.com/challenges/minimum-distances/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** HashMap (last-seen index)

## The problem in my own words

Find the smallest index gap `|i − j|` between two equal elements. Return `-1`
if no value appears twice.

## First-attempt notes

Check every pair, keeping the smallest gap among equal pairs. That's quadratic,
and most of those comparisons are pointless: for a given position, only one
earlier position can possibly be the closest match.

## Key insight that unlocked it

Scanning left to right, the nearest equal element to the left of `j` is the
**most recent** occurrence of `a[j]`. Older occurrences are always farther
away. So keep a map **value → last index seen**, measure the gap when a value
reappears, then overwrite its entry.

## Approach(es)

### Brute force — `MinimumDistancesBruteForce`

All pairs `i < j` with `a[i] == a[j]`, minimise `j − i`.

### Optimal — `MinimumDistancesLastSeen`

One pass with `Dictionary<int, int> lastSeen`: on a hit, update the best gap;
always store `lastSeen[a[j]] = j`.

## Complexity

| Approach    | Time  | Space |
| ----------- | ----- | ----- |
| Brute force | O(n²) | O(1)  |
| Last seen   | O(n)  | O(n)  |

## What tripped me up

- **Overwrite, don't keep the first index.** Storing only the first occurrence
  works for pairs but gives the wrong gap when a value appears three or more
  times: `[5, 0, 5, 5]` must give `1` (the last two), but measuring from the
  first `5` only ever sees gaps `2` and `3`.
- Using `int.MaxValue` as "none found" and mapping it to `-1` at the end keeps
  the loop free of special cases.

## Run it

```bash
cd HackerRank/HashMap/MinimumDistances
dotnet run
```
