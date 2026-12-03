# Diagonal Difference

- **Link:** <https://www.hackerrank.com/challenges/diagonal-difference/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Matrix (direct indexing)

## The problem in my own words

For a square matrix, add up the main diagonal (top-left → bottom-right) and the
anti-diagonal (top-right → bottom-left), and return the absolute difference.

## First-attempt notes

Loop over every cell and test whether it's on a diagonal (`i == j`,
`i + j == n − 1`). It's correct, including the centre cell of odd-sized
matrices that belongs to both, but it inspects `n²` cells to use `2n` of them.

## Key insight that unlocked it

Each row has **exactly one** cell on each diagonal: `(i, i)` and
`(i, n − 1 − i)`. So index them directly, one row at a time, and accumulate the
difference instead of two separate sums.

## Approach(es)

### Basic — `DiagonalDifferenceAllCells`

Double loop with the two membership tests.

### Optimal — `DiagonalDifferenceDirect`

`Σ (arr[i][i] − arr[i][n − 1 − i])`, then `Abs`.

## Complexity

| Approach  | Time  | Space |
| --------- | ----- | ----- |
| All cells | O(n²) | O(1)  |
| Direct    | O(n)  | O(1)  |

## What tripped me up

- The centre of an odd-sized matrix is on **both** diagonals. Using `if / else
  if` in the all-cells version would drop it from one sum. Here it cancels out
  of the difference anyway, but only because both sums include it.

## Run it

```bash
cd HackerRank/Matrix/DiagonalDifference
dotnet run
```
