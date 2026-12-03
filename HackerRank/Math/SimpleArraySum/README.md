# Simple Array Sum

- **Link:** <https://www.hackerrank.com/challenges/simple-array-sum/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math

## The problem in my own words

Return the sum of all numbers in an array.

## First-attempt notes

A running total in one loop. It's the accumulator pattern that most array
problems start from.

## Key insight that unlocked it

Every element contributes, so every element must be read: O(n) is optimal and
there's no "better" second approach to show. With at most 1000 values of at
most 1000, the total (≤ 10⁶) fits in an `int`. Compare
[A Very Big Sum](../AVeryBigSum/), where it doesn't.

## Approach(es)

### Single approach — `SimpleArraySum`

`foreach` with `sum += x` (equivalent to LINQ's `ar.Sum()`).

## Complexity

| Approach    | Time | Space |
| ----------- | ---- | ----- |
| Accumulator | O(n) | O(1)  |

## What tripped me up

- Nothing here. The overflow lesson comes in the next warm-up.

## Run it

```bash
cd HackerRank/Math/SimpleArraySum
dotnet run
```
