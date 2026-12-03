# Subarray Division

- **Link:** <https://www.hackerrank.com/challenges/the-birthday-bar/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Sliding Window (fixed size)

## The problem in my own words

A chocolate bar is a row of squares with numbers on them. Count the ways to cut
a contiguous piece of exactly `m` squares whose numbers add up to `d`.

## First-attempt notes

Try every starting square and add up the next `m`. Neighbouring windows share
`m − 1` squares, though, so most of that adding is repeated.

## Key insight that unlocked it

This is the **fixed-size sliding window**: when the window slides right by one,
exactly one square enters and one leaves. Updating the sum is
`sum += s[i]; sum −= s[i − m]`, O(1) per step instead of O(m).

## Approach(es)

### Brute force — `BirthdayBruteForce`

For each `start` with `start + m ≤ n`, sum `s[start .. start + m − 1]`.

### Optimal — `BirthdaySlidingWindow`

Single loop: add `s[i]`; once `i ≥ m` subtract `s[i − m]`; once `i ≥ m − 1` the
window is full, so compare with `d`.

## Complexity

| Approach       | Time     | Space |
| -------------- | -------- | ----- |
| Brute force    | O(n · m) | O(1)  |
| Sliding window | O(n)     | O(1)  |

## What tripped me up

- **When the window is "full".** Comparing before `i ≥ m − 1` would count
  partial windows that happen to sum to `d`.
- `m` larger than the bar means zero ways. Both loops handle it naturally, and
  the harness tests it.

## Run it

```bash
cd HackerRank/SlidingWindow/SubarrayDivision
dotnet run
```
