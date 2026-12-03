# Queen's Attack II

- **Link:** <https://www.hackerrank.com/challenges/queens-attack-2/problem>
- **Source:** HackerRank (Medium, 30 pts)
- **Pattern:** Matrix (ray casting on a grid)

## The problem in my own words

A queen stands on an `n × n` board (1-indexed, `n` up to 10⁵) with up to 10⁵
obstacles. She attacks along the 8 directions (horizontal, vertical, diagonal)
until she hits the edge or the first obstacle. Obstacles themselves are not
counted. Return the number of attacked squares.

## First-attempt notes

Building an actual `n × n` grid is out: 10¹⁰ cells. Walking the 8 rays square
by square with a hash set of obstacles works and is the natural first solution,
but it still costs O(n) per ray even on an empty board. The obstacle list is
the only real input, so the work should depend on it, not on `n`.

## Key insight that unlocked it

Each ray is fully described by **one number**: how far it reaches. That starts
as the distance to the edge (the smaller of the row and column limits for a
diagonal), and the only thing that can shorten it is the **nearest obstacle on
that ray**. An obstacle at offset `(dr, dc)` lies on a ray exactly when
`dr == 0`, `dc == 0` or `|dr| == |dc|`. Its direction is `(sign dr, sign dc)`
and it sits `max(|dr|, |dc|)` steps away. So a single pass over the obstacles
settles all 8 rays.

## Approach(es)

### Basic — `QueensAttackWalk`

Hash set of obstacle coordinates, then step along each of the 8 directions
until out of bounds or blocked, counting squares.

### Optimal — `QueensAttackNearestObstacle`

`reach[d] = min(edge distance in row, edge distance in column)` for each of the
8 directions. For each obstacle on a ray, `reach[d] = min(reach[d], steps − 1)`.
The answer is `Σ reach`.

## Complexity

| Approach         | Time     | Space |
| ---------------- | -------- | ----- |
| Walk the rays    | O(n + k) | O(k)  |
| Nearest obstacle | O(k)     | O(1)  |

## What tripped me up

- **Diagonal edge distance** is the *minimum* of the two coordinate limits. The
  ray stops at whichever edge comes first.
- Obstacles are blocking, not attackable, hence `steps − 1`.
- The same cell may hold several obstacles. Taking `min` handles that naturally.
- Rows are numbered bottom-to-top on HackerRank, but since all 8 directions are
  symmetric that orientation never matters.

## Run it

```bash
cd HackerRank/Matrix/QueensAttackII
dotnet run
```
