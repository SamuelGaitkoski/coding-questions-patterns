# Mini-Max Sum

- **Link:** <https://www.hackerrank.com/challenges/mini-max-sum/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math

## The problem in my own words

Given five positive integers, add up exactly four of them. Report the smallest
and the largest total possible.

## First-attempt notes

Sorting makes it obvious: the smallest four give the minimum and the largest
four give the maximum. It works, but sorting does far more than needed. Only
the single smallest and single largest values actually matter.

## Key insight that unlocked it

"Sum of four out of five" is **total minus the one left out**. To minimise,
leave out the largest; to maximise, leave out the smallest. So one pass that
tracks total, min and max is enough, and it generalises to "all but one" for
any length.

## Approach(es)

### Basic — `MiniMaxSumSort`

Sort a `long` copy; sum indices `0..n−2` for the min and `1..n−1` for the max.

### Optimal — `MiniMaxSumOnePass`

Single loop for `total`, `smallest`, `largest`; return
`[total − largest, total − smallest]`.

## Complexity

| Approach | Time       | Space |
| -------- | ---------- | ----- |
| Sort     | O(n log n) | O(n)  |
| One pass | O(n)       | O(1)  |

## What tripped me up

- **Overflow.** Four values of 10⁹ add up to 4·10⁹, past `int.MaxValue`, so the
  sums are `long`. That's the actual trap of this "warmup".

## Run it

```bash
cd HackerRank/Math/MiniMaxSum
dotnet run
```
