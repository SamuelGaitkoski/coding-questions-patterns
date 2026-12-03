# Absolute Permutation

- **Link:** <https://www.hackerrank.com/challenges/absolute-permutation/problem>
- **Source:** HackerRank (Medium, 40 pts)
- **Pattern:** Math (secondary: Greedy)

## The problem in my own words

Build a permutation `P` of `1..n` where every value is exactly `k` away from
its (1-indexed) position: `|P[i] − i| = k`. If several exist, return the
lexicographically smallest. If none exist, return `-1`.

## First-attempt notes

Each position has at most two candidates, `i − k` and `i + k`, which smells
like backtracking. But trying the smaller one first never seems to need undoing,
so the question became: *is the greedy actually safe?*

## Key insight that unlocked it

Value `v` can only sit at position `v − k` or `v + k`. So when I reach
position `i`, value `i − k` has exactly two homes: `i − 2k` (already passed and
not taken) or `i`. If I don't take it now, nobody ever will. So **taking `i − k`
whenever it's free is forced**, and the greedy is correct with no backtracking.

Running it reveals a rigid shape: the first `k` positions take `+k`, the next
`k` take `−k`, then `+k` again, and so on. Each `+k` block is paired with a
`−k` block, so a solution exists **iff `n` is a multiple of `2k`** (or `k = 0`,
the identity).

## Approach(es)

### Basic — `AbsolutePermutationGreedy`

Walk `i = 1..n`, take `i − k` if it is in range and unused, else `i + k` if it
is in range and unused, else fail. Track used values in a `bool[]`.

### Optimal — `AbsolutePermutationFormula`

`k == 0` → identity. `n % 2k != 0` → `-1` immediately. Otherwise
`P[i] = i + k` when block `(i − 1) / k` is even, `i − k` when it's odd.

## Complexity

| Approach | Time | Extra space |
| -------- | ---- | ----------- |
| Greedy   | O(n) | O(n)        |
| Formula  | O(n) | O(1)        |

Both are linear because the output itself is size `n`. The formula decides
feasibility in O(1) before doing any work, needs no bookkeeping, and turns
"why does greedy work" into a statement you can check by eye. The harness
confirms both agree for every `n ≤ 40` and `k ≤ n`.

## What tripped me up

- **`k = 0`** must be special-cased in the formula; `n % 0` throws.
- An odd `n` with `k > 0` is always impossible. It's just a special case of
  `n % 2k != 0`, so no separate check is needed.

## Run it

```bash
cd HackerRank/Math/AbsolutePermutation
dotnet run
```
