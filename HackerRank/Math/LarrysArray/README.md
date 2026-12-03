# Larry's Array

- **Link:** <https://www.hackerrank.com/challenges/larrys-array/problem>
- **Source:** HackerRank (Medium, 40 pts)
- **Pattern:** Math (permutation parity; secondary: Sorting)

## The problem in my own words

`A` is a permutation of `1..n`. The only allowed move picks three consecutive
elements and rotates them, `ABC → BCA`. Can `A` be sorted with any number of
moves?

## First-attempt notes

My first approach was to just try sorting it: bring `1` to the front, then `2`,
and so on. Every value can be pulled left two places with a double rotation
(`ABC → CAB`) or one place with a single rotation (`ABC → BCA`), so the first
`n − 2` values always land. Everything comes down to whether the **last two**
end up in order, and I wanted to know *why* that ever fails.

## Key insight that unlocked it

A 3-rotation equals **two swaps**, so it never changes a permutation's
**parity** (even/odd number of inversions). The sorted array is even, so an odd
permutation can never be sorted. And the simulation above shows every even
permutation *can* be sorted. So:

> sortable ⇔ the permutation is even.

Parity doesn't even need inversion counting. Decompose the permutation into
**cycles**: a cycle of length `L` is `L − 1` swaps, so the whole permutation is
`n − cycles` swaps, and parity is `(n − cycles) mod 2`.

## Approach(es)

### Basic — `LarrysArraySimulate`

For each target position, find the value that belongs there and move it left
using double rotations (two places) and a final single rotation (one place) if
needed. Then check the last two elements.

### Optimal — `LarrysArrayParity`

Follow `i → A[i] − 1` with a visited array to count cycles, then return `YES`
iff `n − cycles` is even.

## Complexity

| Approach                  | Time       | Space |
| ------------------------- | ---------- | ----- |
| Simulate rotations        | O(n²)      | O(n)  |
| Inversion count (alt.)    | O(n log n) | O(n)  |
| Cycle parity              | O(n)       | O(n)  |

## What tripped me up

- **Which way a rotation moves things.** `ABC → BCA` moves `B` (not `C`) to the
  front; reaching `CAB` takes *two* rotations. My first version used two
  rotations for the one-step move and failed `[3, 1, 2]`. The randomized
  cross-check against the parity method caught it.
- A reversed array isn't automatically "unsortable". `[4,3,2,1]` is two swaps
  (even) and works; `[3,2,1]` is one swap (odd) and doesn't.

## Run it

```bash
cd HackerRank/Math/LarrysArray
dotnet run
```
