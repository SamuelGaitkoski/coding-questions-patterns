# Utopian Tree

- **Link:** <https://www.hackerrank.com/challenges/utopian-tree/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Math (closed form, bit manipulation)

## The problem in my own words

A tree is planted at 1 m. Growth cycles alternate: spring **doubles** the
height, summer **adds 1 m**. Starting with spring, how tall is it after `n`
cycles?

## First-attempt notes

A loop that alternates `×2` and `+1` is the obvious answer, and with
`n ≤ 60` it's plenty fast. The interesting part is that the heights
`1, 2, 3, 6, 7, 14, 15, 30, 31, …` look like they come from a formula.

## Key insight that unlocked it

Look at the heights after each full year in binary: `1, 11, 111, 1111, …`. A
year maps `h → 2h + 1`, which is **shift left and set the lowest bit**, so it
just appends a `1`. After `y` full years the height is `2^(y+1) − 1`, and an
extra spring (odd `n`) shifts once more: `2^(y+2) − 2`.

## Approach(es)

### Basic — `UtopianTreeSimulate`

Loop cycles `1..n`: odd cycles double, even cycles add one.

### Optimal — `UtopianTreeBits`

`y = n / 2`; `h = (1 << (y + 1)) − 1`; if `n` is odd, `h << 1`.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| Simulate | O(n) | O(1)  |
| Bits     | O(1) | O(1)  |

## What tripped me up

- **Shift on `1L`.** `n = 60` gives `2³¹ − 1`, and `1 << 31` on an `int`
  is negative, so the shift has to happen on a `long`.
- Cycle 1 is spring, so odd cycle numbers double. Getting the order backwards
  (`+1` first) still gives `2` for `n = 1` by coincidence, but `4` instead of
  `3` for `n = 2`.

## Run it

```bash
cd HackerRank/Math/UtopianTree
dotnet run
```
