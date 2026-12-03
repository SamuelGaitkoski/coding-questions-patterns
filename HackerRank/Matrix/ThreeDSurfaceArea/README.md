# 3D Surface Area

- **Link:** <https://www.hackerrank.com/challenges/3d-surface-area/problem>
- **Source:** HackerRank (Medium, 30 pts)
- **Pattern:** Matrix (neighbour scanning)

## The problem in my own words

Each cell of an `H × W` board holds a stack of `A[i][j]` unit cubes. Glued
together, they form a 3-D shape. Return its total surface area, including the
bottom.

## First-attempt notes

Start from what a surface is: the faces of unit cubes that don't touch another
cube. So I can visit every cube and check each of its 6 faces. That's correct
and simple, but the work grows with the **total number of cubes** (up to
100 × 100 × 100), not the size of the board.

## Key insight that unlocked it

Think per **stack** instead of per cube:

- Any non-empty stack shows exactly **one top and one bottom**, however tall.
- Towards a neighbour of height `n`, a stack of height `h` shows only the part
  that **sticks out above** it: `max(0, h − n)`. Off the board, `n = 0`.

Each shared wall is counted from both sides, but only the taller side
contributes, so nothing is double-counted.

## Approach(es)

### Basic — `SurfaceAreaPerCube`

For each cell and each level `1..h`, add 1 for the top (top level), 1 for the
bottom (level 1), and 1 per side whose neighbour stack is lower than this level.

### Optimal — `SurfaceAreaPerStack`

For each non-empty cell: `2 + Σ max(0, h − neighbour)` over the 4 neighbours.

## Complexity

| Approach  | Time                  | Space |
| --------- | --------------------- | ----- |
| Per cube  | O(H · W · max height) | O(1)  |
| Per stack | O(H · W)              | O(1)  |

## What tripped me up

- **Empty cells** (height 0) have no top or bottom. Adding `2` unconditionally
  over-counts holes. (HackerRank guarantees `A[i][j] ≥ 1`, but a hole is the
  case that proves the formula.)
- A single `HeightAt` helper that returns 0 off the board removes four separate
  edge checks.

## Run it

```bash
cd HackerRank/Matrix/ThreeDSurfaceArea
dotnet run
```
