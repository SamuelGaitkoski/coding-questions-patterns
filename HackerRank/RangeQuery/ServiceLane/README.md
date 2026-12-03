# Service Lane

- **Link:** <https://www.hackerrank.com/challenges/service-lane/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Range Query (sparse table)

## The problem in my own words

A lane is split into segments with widths `width[k]`. For each query `[i, j]`,
the widest vehicle that can travel from segment `i` to `j` is limited by the
**narrowest** segment in between. Return the minimum width for every query.

## First-attempt notes

Scanning the range for each query is the obvious answer and what HackerRank's
limits allow (`n ≤ 10⁵`, `q ≤ 1000`, ranges ≤ 1000). But it repeats work: many
queries cover overlapping stretches, and each recomputes the same minimums.
With more or longer queries, O(q · n) stops scaling.

## Key insight that unlocked it

This is a textbook **range minimum query** on a static array, and min has a
special property: it's **idempotent** (`min(x, x) = x`), so overlapping pieces
don't double-count. That enables a **sparse table**:

- Precompute the min of every block whose length is a power of two:
  `table[p][k] = min(width[k .. k + 2ᵖ − 1])`, each built from two blocks of
  half the size.
- Any range `[i, j]` of length `L` is covered by **two** blocks of size
  `2ᵖ ≤ L`, one starting at `i` and one ending at `j`. They may overlap, which
  is fine for min. So every query costs O(1).

## Approach(es)

### Basic — `ServiceLaneScan`

For each query, loop `k = i..j` taking the min.

### Optimal — `ServiceLaneSparseTable`

Build `log[len]`, then `table[0] = width` and
`table[p][k] = min(table[p−1][k], table[p−1][k + 2ᵖ⁻¹])`. Answer each query
with `p = log[j − i + 1]` and `min(table[p][i], table[p][j − 2ᵖ + 1])`.

## Complexity

| Approach     | Time                    | Space      |
| ------------ | ----------------------- | ---------- |
| Scan         | O(q · n)                | O(1)       |
| Sparse table | O(n log n + q)          | O(n log n) |

The sparse table pays off once there are many queries. For a handful of short
ones the scan is simpler and just as fast. A segment tree would also support
**updates**, but this lane never changes.

## What tripped me up

- **Row lengths shrink.** Level `p` only has `n − 2ᵖ + 1` valid starting
  positions; allocating full-length rows reads garbage at the end.
- The second block starts at `j − 2ᵖ + 1`, not `j − 2ᵖ`. Off by one here
  misses the last segment.

## Run it

```bash
cd HackerRank/RangeQuery/ServiceLane
dotnet run
```
