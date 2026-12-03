# Matrix Layer Rotation

- **Link:** <https://www.hackerrank.com/challenges/matrix-rotation-algo/problem>
- **Source:** HackerRank (Hard, 80 pts)
- **Pattern:** Matrix (ring traversal)

## The problem in my own words

Split an `m × n` matrix into concentric rings ("layers") and rotate every ring
**anticlockwise** by `r` positions, with `r` up to 10⁹. `min(m, n)` is even, so
every layer is a real ring with no single middle row or column. Print the
result.

## First-attempt notes

Rotating one step at a time is easy to picture: walk the ring, shift each value
along, wrap the first one to the end. Doing it `r = 10⁹` times is not. The
first improvement is to notice a ring of length `L` comes back to itself after
`L` steps, so only `r mod L` steps matter. That's the basic version, but it's
still O(L) work per step, up to O(L²) per ring.

## Key insight that unlocked it

Flatten each ring into a list of coordinates in clockwise order. Then rotating
anticlockwise by `r` is plain **index arithmetic**:

```
newValue[i] = oldValue[(i + r) mod L]
```

No repeated shifting. Each cell is read once and written once. The 2-D problem
becomes a 1-D "rotate an array" problem per ring.

## Approach(es)

### Basic — `MatrixRotationStepByStep`

For each layer, build its clockwise coordinate list, then perform
`r mod L` single-step shifts (save the first value, move every cell's value
from its clockwise successor, put the saved value last).

### Optimal — `MatrixRotationIndexShift`

For each layer, build the coordinate list once and write
`result[ring[i]] = matrix[ring[(i + r mod L) mod L]]`.

## Complexity

| Approach        | Time                 | Space (per ring) |
| --------------- | -------------------- | ---------------- |
| Step by step    | O(m · n · (m + n))   | O(m + n)         |
| Index shift     | O(m · n)             | O(m + n)         |

## What tripped me up

- **Direction.** Anticlockwise rotation means each cell takes the value of its
  *clockwise successor*, so it's `i + r`, not `i − r`. The sample output is the
  quickest way to check.
- **Ring walk corners.** Each side's loop stops one short (`c < right`,
  `row < bottom`, …) so corners aren't listed twice. The ring length comes out
  to `2·(h + w) − 4`.
- `r` is per ring: an inner ring is shorter, so `r mod L` differs per layer.

## Run it

```bash
cd HackerRank/Matrix/MatrixLayerRotation
dotnet run
```
