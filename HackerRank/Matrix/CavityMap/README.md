# Cavity Map

- **Link:** <https://www.hackerrank.com/challenges/cavity-map/problem>
- **Source:** HackerRank (Easy, 30 pts)
- **Pattern:** Matrix (neighbour comparison)

## The problem in my own words

A square grid holds depth digits. An interior cell (not on the border) is a
cavity if it's strictly deeper than its four neighbours: up, down, left and
right. Replace every cavity with `X`.

## First-attempt notes

Loop over interior cells and compare with the four neighbours. The question is
whether it's safe to write `X` into the same grid I'm still reading from.

## Key insight that unlocked it

Writing in place happens to be safe: a cavity is strictly deeper than its
neighbours, so none of them can be a cavity too, and a later comparison never
meets an `X`. But that's an argument the code silently depends on. Reading
from the **original** grid and writing to a **copy** removes the dependency
entirely. It's the same rule that matters in Game of Life–style problems, where
in-place updates really do corrupt the answer.

## Approach(es)

### Basic — `CavityMapInPlace`

Copy to a `char[][]`, mark cavities as they're found, rebuild strings.

### Better — `CavityMapReadOnly`

Compare against `grid` (never modified) and write into a per-row `char[]`.
Border rows are reused as-is, and only interior columns are checked.

## Complexity

| Approach  | Time  | Space |
| --------- | ----- | ----- |
| In place  | O(n²) | O(n²) |
| Read-only | O(n²) | O(n²) |

Same cost. The second is correct by construction rather than by argument, and
the randomized harness confirms the two always agree.

## What tripped me up

- **Strictly greater.** A cell equal to any neighbour isn't a cavity (the
  `155` test case).
- **Borders.** Grids of size 1 or 2 have no interior, so the loops must start
  at 1 and stop before `n − 1`.

## Run it

```bash
cd HackerRank/Matrix/CavityMap
dotnet run
```
