# Encryption

- **Link:** <https://www.hackerrank.com/challenges/encryption/problem>
- **Source:** HackerRank (Medium, 30 pts)
- **Pattern:** Strings (secondary: Matrix)

## The problem in my own words

Strip the spaces from a sentence (length `L`), write it row by row into the
smallest near-square grid (`cols = ⌈√L⌉`, `rows = ⌊√L⌋` or one more if that's
too small), then read it out column by column, putting a space between columns.

## First-attempt notes

The statement literally describes a grid, so my first version built one:
fill a 2-D array, then read the columns. The only fiddly part is the last row,
which may be short. Empty cells must be skipped, not printed.

## Key insight that unlocked it

The grid doesn't need to exist. When text is written row-major into `cols`
columns, **column `c` is every `cols`-th character starting at `c`**:
`text[c], text[c + cols], text[c + 2·cols], …`. A strided loop reads the
columns straight from the string, and a short last row is handled automatically
because the stride just runs past the end. Notice the row count never matters
for the output, only `cols`.

## Approach(es)

### Basic — `EncryptionGrid`

Allocate a `char?[rows, cols]`, place `text[i]` at `(i / cols, i % cols)`, then
read each column top-down, skipping `null` cells.

### Optimal — `EncryptionStride`

For `c = 0 .. cols − 1`, append `text[i]` for `i = c, c + cols, …` and a space
between columns. No grid.

## Complexity

| Approach | Time | Space (beyond output) |
| -------- | ---- | --------------------- |
| Grid     | O(L) | O(rows · cols)        |
| Stride   | O(L) | O(1)                  |

## What tripped me up

- **Floating-point `sqrt`.** `Math.Sqrt` on a perfect square can land a hair
  off. Correcting `rows` with integer checks (`rows² ≤ L < (rows+1)²`) makes the
  size computation exact.
- `rows · cols ≥ L` must hold: `L = 10` gives `rows = 3, cols = 4` (12 ≥ 10), but
  `L = 8` gives `rows = 2, cols = 3` → 6 < 8, so `rows` becomes 3.

## Run it

```bash
cd HackerRank/Strings/Encryption
dotnet run
```
