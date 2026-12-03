# Divisible Sum Pairs

- **Link:** <https://www.hackerrank.com/challenges/divisible-sum-pairs/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** HashMap (secondary: Math)

## The problem in my own words

Count index pairs `i < j` where `ar[i] + ar[j]` is a multiple of `k`.

## First-attempt notes

Two nested loops over all pairs. With `n ≤ 100` that's all HackerRank needs,
but it's the same shape as Two Sum's brute force, and the same trick applies.

## Key insight that unlocked it

Divisibility only cares about **remainders**: `(x + y) % k == 0` iff
`x % k + y % k ≡ 0 (mod k)`. So for a number with remainder `r`, every
**earlier** number with remainder `(k − r) % k` is a partner. That's Two Sum
with a remainder counter in place of a value map. The `% k` on `k − r` sends
`r = 0` to bucket `0`, since multiples of `k` pair with each other.

## Approach(es)

### Brute force — `DivisibleSumPairsBruteForce`

All pairs `i < j`, test `(ar[i] + ar[j]) % k`.

### Optimal — `DivisibleSumPairsRemainders`

For each `x`: add `seen[(k − x % k) % k]` to the answer, *then* increment
`seen[x % k]`.

## Complexity

| Approach    | Time     | Space |
| ----------- | -------- | ----- |
| Brute force | O(n²)    | O(1)  |
| Remainders  | O(n + k) | O(k)  |

## What tripped me up

- **Check before insert.** Counting partners before adding the current number
  keeps an element from pairing with itself and counts each pair once (the
  same ordering trick as Two Sum).
- Without the final `% k`, remainder `0` would look up bucket `k`, which is out
  of range.

## Run it

```bash
cd HackerRank/HashMap/DivisibleSumPairs
dotnet run
```
