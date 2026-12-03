# Cut the Sticks

- **Link:** <https://www.hackerrank.com/challenges/cut-the-sticks/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Sorting

## The problem in my own words

Each round, find the shortest stick, cut that length off every stick, and throw
away the ones that hit zero. Report how many sticks there are at the start of
each round, until none remain.

## First-attempt notes

Simulating it literally works: find the min, subtract, remove zeros, repeat.
With all-distinct lengths there are `n` rounds of O(n) work each, so it's
quadratic, and most of that work is subtraction whose results are never
needed.

## Key insight that unlocked it

Subtracting the same amount from every stick **doesn't change their order**.
So each round simply removes all sticks of the next-smallest *original*
length. After sorting once, a new round begins at every index `i` where the
length changes, and `n − i` sticks are still alive at that point.

## Approach(es)

### Basic — `CutTheSticksSimulate`

`List<int>`; loop: record count, subtract the min from all, `RemoveAll(0)`.

### Optimal — `CutTheSticksSorted`

Sort a copy; for each `i` where `sorted[i] != sorted[i − 1]` (or `i == 0`),
append `n − i`.

## Complexity

| Approach | Time       | Space |
| -------- | ---------- | ----- |
| Simulate | O(n²)      | O(n)  |
| Sorted   | O(n log n) | O(n)  |

(With HackerRank's small value range, `1..1000`, a counting sort would make it
O(n + V).)

## What tripped me up

- Equal lengths vanish **in the same round**, so only *distinct* lengths start a
  round. Counting every index would print too many rounds.

## Run it

```bash
cd HackerRank/Sorting/CutTheSticks
dotnet run
```
