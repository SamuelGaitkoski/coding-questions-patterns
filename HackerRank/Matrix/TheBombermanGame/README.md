# The Bomberman Game

- **Link:** <https://www.hackerrank.com/challenges/bomber-man/problem>
- **Source:** HackerRank (Medium, 40 pts)
- **Pattern:** Matrix (secondary: Math — cycle detection)

## The problem in my own words

A grid holds bombs (`O`) and empty cells (`.`). The initial bombs are planted
at second 0, and each bomb explodes 3 seconds after it was planted, clearing
its own cell and its 4 neighbours (no chain reactions). Bomberman idles at
second 1, then alternates: fill every empty cell with bombs (even seconds),
then the bombs due that second explode (odd seconds). Print the grid after `n`
seconds, with `n` up to 10⁹.

## First-attempt notes

Simulating is the natural start: store each bomb's planting time, plant on even
seconds, detonate on odd ones. It's a good way to understand the rules, and it's
the oracle in the test harness. But `n = 10⁹` steps over a 200 × 200 grid is far
too slow. Printing the simulated states for small `n`, though, shows the
pattern immediately.

## Key insight that unlocked it

The process is **periodic with period 4** after the first second:

| n            | grid                                                        |
| ------------ | ----------------------------------------------------------- |
| 1            | the initial grid                                            |
| even         | completely full                                             |
| 3, 7, 11, …  | full grid, then the *initial* bombs explode                 |
| 5, 9, 13, …  | full grid, then the *survivors of that blast* explode       |

So any `n` maps to one of four states, and at most **two** detonations ever
need computing.

## Approach(es)

### Basic — `BomberManSimulate`

Keep `plantedAt[r, c]` (`-1` = empty). For `t = 2..n`: on even `t` fill empty
cells with `t`. On odd `t`, collect every bomb planted at `t − 3` *before*
clearing, then clear each one's blast area.

### Optimal — `BomberManCycle`

`n == 1` → input. Even `n` → all `O`. Otherwise compute
`first = Detonate(input)` (a full grid minus the blast areas of the input's
bombs). Return `first` if `n % 4 == 3`, else `Detonate(first)`.

## Complexity

| Approach   | Time         | Space    |
| ---------- | ------------ | -------- |
| Simulation | O(n · R · C) | O(R · C) |
| Cycle      | O(R · C)     | O(R · C) |

## What tripped me up

- **Collect, then clear.** If clearing happens while scanning, a due bomb next to
  another due bomb gets wiped before it's visited and never explodes. The
  result differs from the rules.
- **`n == 1` is not part of the cycle.** `1 % 4 == 1` would otherwise send it to
  the "second blast" state.
- The second blast is computed from the **first blast's result**: the cells
  that survived are exactly the bombs that were planted at second 2.

## Run it

```bash
cd HackerRank/Matrix/TheBombermanGame
dotnet run
```
