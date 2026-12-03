# The Grid Search

- **Link:** <https://www.hackerrank.com/challenges/the-grid-search/problem>
- **Source:** HackerRank (Medium, 30 pts)
- **Pattern:** Matrix (secondary: Strings — Rabin–Karp)

## The problem in my own words

Given a grid of digits `G` (`R × C`, up to 1000 × 1000) and a smaller pattern
`P` (`r × c`), decide whether `P` appears as a contiguous rectangular block
inside `G`.

## First-attempt notes

The obvious approach is to try every top-left corner and compare. It's what
most accepted solutions do, and it passes HackerRank's tests, but its worst
case is nasty: on grids full of near-matches (think lots of `0`s and `1`s),
every corner can compare almost the whole pattern, giving
O(R · C · r · c) ≈ 10¹² at the limits.

## Key insight that unlocked it

String matching already has a trick for "compare a window at every offset
without re-reading it": **Rabin–Karp rolling hashes**. Lift it to two
dimensions:

1. Hash every width-`c` window of each grid row. With prefix hashes, each
   window hash costs O(1), O(R · C) total.
2. Now each column `j` of those window hashes is like a string of "letters".
   Roll a height-`r` window down it, again O(1) per step.
3. A 2-D window whose hash equals the pattern's hash is a candidate. **Verify**
   it character by character, so a collision can only cost time, never give a
   wrong answer.

Two different bases (one per direction) keep the row and column structure
separate in the hash.

## Approach(es)

### Brute force — `GridSearchBruteForce`

For each `(top, left)`, compare `P[k]` against `G[top + k]` at offset `left`
with `string.CompareOrdinal`, bailing out at the first mismatched row.

### Optimal — `GridSearchRollingHash`

Prefix hashes per row give `rowHash[i][j]` for every window. For each column
`j`, roll vertically: `h = h · Bᵥ + rowHash[i][j]`, then subtract the row that
fell out (`rowHash[i − r][j] · Bᵥʳ`). Compare with the pattern hash and verify
on equality.

## Complexity

| Approach     | Time                       | Space   |
| ------------ | -------------------------- | ------- |
| Brute force  | O(R · C · r · c) worst     | O(1)    |
| Rolling hash | O(R · C) expected          | O(R · C)|

## What tripped me up

- **Mapping digits to `1..10`, not `0..9`.** If `'0'` contributed nothing,
  `"012"` and `"12"` would share a hash. Every window here has the same width,
  so it can't actually bite, but it's the safe default for rolling hashes.
- **Negative modulo.** C#'s `%` keeps the sign, so subtracting a window needs
  `((x % M) + M) % M`.
- **Overflow headroom.** Every multiply is `(< M) · (< M)` ≈ 10¹⁸, inside a
  `long`, as long as each value is reduced before the next multiply.
- A pattern taller or wider than the grid is an immediate `NO` (and would
  otherwise produce negative array sizes).

## Run it

```bash
cd HackerRank/Matrix/TheGridSearch
dotnet run
```
