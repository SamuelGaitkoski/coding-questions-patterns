# Drawing Book

- **Link:** <https://www.hackerrank.com/challenges/drawing-book/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math

## The problem in my own words

A book has pages `1..n`. Opening it shows page 1 on the right. Each turn
reveals the next two pages, `(2, 3)`, `(4, 5)`, and so on. I can start from the
front or from the back. What's the fewest turns to reach page `p`?

## First-attempt notes

Simulating both directions works: count turns from the front until `p` is on
the open spread, count turns from the back the same way, take the smaller. The
fiddly part is the back cover: whether the last page is alone depends on
whether `n` is even.

## Key insight that unlocked it

Number the spreads instead of the pages. Spread `k` shows pages `2k` and
`2k + 1` (spread 0 is the cover plus page 1). So page `p` is on spread `p / 2`
and the last spread is `n / 2`, with integer division handling odd and even
`n` uniformly. Turns from the front are `p / 2`; from the back, `n / 2 − p / 2`.

## Approach(es)

### Basic — `PageCountSimulate`

Walk the left page `0, 2, 4, …` until the spread contains `p`; walk back from
the last spread's left page `n / 2 · 2`; return the minimum.

### Optimal — `PageCountFormula`

`min(p / 2, n / 2 − p / 2)`.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| Simulate | O(n) | O(1)  |
| Formula  | O(1) | O(1)  |

## What tripped me up

- **Even `n`.** With 6 pages, page 6 is alone on the last spread, so reaching
  page 5 from the back still takes a turn. Computing "from the back" as
  `(n − p) / 2` gets this wrong (`(6 − 5) / 2 = 0`), while spread numbers get it
  right (`3 − 2 = 1`).

## Run it

```bash
cd HackerRank/Math/DrawingBook
dotnet run
```
