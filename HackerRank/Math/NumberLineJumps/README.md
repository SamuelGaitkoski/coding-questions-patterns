# Number Line Jumps

- **Link:** <https://www.hackerrank.com/challenges/kangaroo/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math

## The problem in my own words

Two kangaroos start at `x1 < x2` on a number line and jump at the same moments,
`v1` and `v2` units per jump. Will they ever be at the same spot **after the
same number of jumps**?

## First-attempt notes

Simulating works if I know when to stop. Once the back kangaroo has passed the
front one, they can never land together. With HackerRank's bounds (≤ 10⁴)
that's at most 10⁴ steps. But a loop with a magic bound is a hint that there's
a formula.

## Key insight that unlocked it

After `t` jumps they're at `x1 + t·v1` and `x2 + t·v2`. Setting them equal:

```
t = (x2 − x1) / (v1 − v2)
```

They meet iff `t` is a **non-negative whole number**. Since `x2 > x1`, that
needs `v1 > v2` (the back one is faster) and `(x2 − x1)` divisible by
`(v1 − v2)`. The gap must close in exact steps of `v1 − v2`.

## Approach(es)

### Basic — `KangarooSimulate`

Advance both; `YES` on equal positions, `NO` as soon as the back one overtakes.

### Optimal — `KangarooFormula`

`v1 <= v2` → `NO`; else `YES` iff `(x2 − x1) % (v1 − v2) == 0`.

## Complexity

| Approach | Time                     | Space |
| -------- | ------------------------ | ----- |
| Simulate | O(bound) = O(10⁴)        | O(1)  |
| Formula  | O(1)                     | O(1)  |

## What tripped me up

- **Overshooting.** Being faster isn't enough. A gap of 3 closing by 4 per jump
  skips straight past the meeting point.
- `v1 == v2` must be handled before the modulo, or it's a division by zero.

## Run it

```bash
cd HackerRank/Math/NumberLineJumps
dotnet run
```
