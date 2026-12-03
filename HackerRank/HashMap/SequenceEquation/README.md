# Sequence Equation

- **Link:** <https://www.hackerrank.com/challenges/permutation-equation/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** HashMap (inverse lookup)

## The problem in my own words

`p` is a permutation of `1..n`, 1-indexed. For each `x` from `1` to `n`, find
the `y` such that `p(p(y)) = x`, and output the `y`s in order.

## First-attempt notes

Working backwards: first find the index `i` where `p(i) = x`, then the index
`y` where `p(y) = i`. Each "find the index of a value" is a linear scan, so
that's two scans per `x`, quadratic overall.

## Key insight that unlocked it

"Where is value `v`?" asked over and over is the cue to precompute a
**value → index** map, and for a permutation that map is just the **inverse
permutation**, an array. With `inv[p(i)] = i`, the answer is simply
`y = inv[inv[x]]`.

## Approach(es)

### Basic — `PermutationEquationSearch`

For each `x`: `i = IndexOf(p, x) + 1`, then `y = IndexOf(p, i) + 1`.

### Optimal — `PermutationEquationInverse`

Fill `inv` in one pass, then read `inv[inv[x]]` for each `x`.

## Complexity

| Approach | Time  | Space |
| -------- | ----- | ----- |
| Search   | O(n²) | O(1)  |
| Inverse  | O(n)  | O(n)  |

## What tripped me up

- **1-based vs 0-based.** `p(i)` is `p[i − 1]`. Making `inv` 1-indexed (size
  `n + 1`) keeps the formula exactly as written in the problem.
- The harness also checks the definition directly, `p(p(y)) = x`, rather than
  only comparing the two methods with each other.

## Run it

```bash
cd HackerRank/HashMap/SequenceEquation
dotnet run
```
