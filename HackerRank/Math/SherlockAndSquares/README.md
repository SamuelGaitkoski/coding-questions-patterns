# Sherlock and Squares

- **Link:** <https://www.hackerrank.com/challenges/sherlock-and-squares/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Math

## The problem in my own words

For each query `[a, b]` (up to 10⁹), count how many perfect squares lie in the
range, ends included.

## First-attempt notes

Walk the range and test each number with `sqrt`. It's correct, but a single
query can cover 10⁹ numbers, and there can be 100 queries.

## Key insight that unlocked it

Count **roots**, not numbers. The squares in `[a, b]` are exactly `k²` for
`k = ⌈√a⌉ … ⌊√b⌋`, so the answer is `⌊√b⌋ − ⌈√a⌉ + 1`. The range of roots is
only about √10⁹ ≈ 31,623 wide, and the formula doesn't even walk it.

## Approach(es)

### Brute force — `SquaresBruteForce`

For each `x` in `[a, b]`, compute the integer square root and check `r · r == x`.

### Optimal — `SquaresByRoots`

`high = ⌊√b⌋`; `low = ⌊√a⌋`, bumped by one if `low² < a`. Return
`max(0, high − low + 1)`.

## Complexity

| Approach    | Time     | Space |
| ----------- | -------- | ----- |
| Brute force | O(b − a) | O(1)  |
| Roots       | O(1)     | O(1)  |

## What tripped me up

- **Floating-point roots.** `(long)Math.Sqrt(x)` can be off by one near exact
  squares for large `x`. A small integer correction loop makes it exact.
- **Ceiling vs floor.** `a` itself may be a square (`a = 25` → `⌈√a⌉ = 5`), and
  that must still count. That's why `low` is only bumped when `low² < a`.

## Run it

```bash
cd HackerRank/Math/SherlockAndSquares
dotnet run
```
