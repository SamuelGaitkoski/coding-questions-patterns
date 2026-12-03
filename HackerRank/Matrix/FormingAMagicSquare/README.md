# Forming a Magic Square

- **Link:** <https://www.hackerrank.com/challenges/magic-square-forming/problem>
- **Source:** HackerRank (Medium, 20 pts)
- **Pattern:** Matrix (secondary: Math)

## The problem in my own words

I get a 3×3 grid of digits 1–9 (repeats allowed). I may overwrite any cell, and
turning `a` into `b` costs `|a − b|`. Find the cheapest way to turn the grid into
a magic square: the digits 1–9 each used once, with every row, column and both
diagonals summing to the same value.

## First-attempt notes

My first idea was to fix cells one by one, nudging sums towards the target. That
fails because changing one cell affects a row, a column and maybe a diagonal at
once, so greedy local fixes undo each other. The space is tiny, though: there
are only 9! ways to place 1–9, so I can simply try them all.

## Key insight that unlocked it

The magic constant is forced: 1 + … + 9 = 45 over 3 rows, so every line sums to
**15**. From there the structure is rigid: 5 must be in the centre and the even
numbers in the corners. So there is exactly **one** 3×3 magic square up to
symmetry (the *Lo Shu* square), giving **8** squares in total (4 rotations × 2
mirror images). Checking 8 candidates is all that's needed.

## Approach(es)

### Brute force — `FormingMagicSquareBruteForce`

Backtrack over all permutations of 1–9 placed row-major. When a full grid is
built, check the 3 rows, 3 columns and 2 diagonals; if it is magic, compute the
cost against the input and keep the minimum. It does no clever work and is
clearly correct, which also makes it a good check for the optimal version.

### Optimal — `FormingMagicSquareLoShu`

Start from the Lo Shu square `8 1 6 / 3 5 7 / 4 9 2`. Rotate it 90° four times,
mirror it, and rotate four more times. That produces all 8 magic squares
without hard-coding them. Return the cheapest cost.

## Complexity

| Approach    | Time            | Space |
| ----------- | --------------- | ----- |
| Brute force | O(9! · 9) ≈ 3.3M ops | O(9)  |
| Lo Shu      | O(8 · 9) = O(1) | O(1)  |

## What tripped me up

- The target squares must contain **distinct** 1–9. A grid where every line sums
  to 15 but repeats a digit (e.g. all 5s) is not a valid answer, so I can't just
  "balance the sums".
- The rotation index math: clockwise is `new[r][c] = old[2 − c][r]`. Getting the
  mirror and rotation right means all 8 squares appear exactly once.

## Run it

```bash
cd HackerRank/Matrix/FormingAMagicSquare
dotnet run
```
