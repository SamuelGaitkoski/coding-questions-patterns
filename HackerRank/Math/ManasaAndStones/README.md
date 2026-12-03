# Manasa and Stones

- **Link:** <https://www.hackerrank.com/challenges/manasa-and-stones/problem>
- **Source:** HackerRank (Easy, 30 pts)
- **Pattern:** Math (counting combinations)

## The problem in my own words

A trail has `n` stones; the first is `0`, and each next stone is either `a` or
`b` larger than the previous one. List every possible value of the **last**
stone, in ascending order.

## First-attempt notes

Enumerating every path is 2ⁿ⁻¹, hopeless for `n = 1000`. But many paths end on
the same value, so tracking the **set** of reachable values stone by stone keeps
it to at most `n` values per step. That's the basic version.

## Key insight that unlocked it

Addition is commutative: the final value depends only on **how many** of the
`n − 1` steps were `a` and how many were `b`, not their order. With `i` steps of
the bigger difference, the last stone is `i·big + (n − 1 − i)·small`. That's
`n` values for `i = 0 … n − 1`, already ascending since each extra big step
adds `big − small > 0`.

## Approach(es)

### Basic — `StonesReachableSets`

Start with `{0}`; for each of the `n − 1` steps, map every value `v` to
`v + a` and `v + b` in a new set. Sort at the end.

### Optimal — `StonesCountBigSteps`

If `a == b`, return `[(n − 1)·a]`. Otherwise emit `i·big + (n − 1 − i)·small`
for `i = 0 … n − 1`.

## Complexity

| Approach        | Time  | Space |
| --------------- | ----- | ----- |
| Path enumeration| O(2ⁿ) | O(n)  |
| Reachable sets  | O(n²) | O(n)  |
| Count big steps | O(n)  | O(1)  |

## What tripped me up

- **`a == b`** gives one value, not `n` copies of it. The formula would print
  duplicates without the special case.
- `a > b` is allowed, so take `min`/`max` first to keep the output ascending.
- `n` counts **stones**, not steps: there are `n − 1` differences.

## Run it

```bash
cd HackerRank/Math/ManasaAndStones
dotnet run
```
