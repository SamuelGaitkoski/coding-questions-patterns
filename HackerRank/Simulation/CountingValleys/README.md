# Counting Valleys

- **Link:** <https://www.hackerrank.com/challenges/counting-valleys/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Simulation (running altitude)

## The problem in my own words

A hike is a sequence of `U` and `D` steps that starts and ends at sea level.
Count the valleys, meaning each separate stretch spent below sea level.

## First-attempt notes

It's natural to think about detecting "entering" a valley (a `D` from altitude
0), but then I'd also need to know it ends properly. Since the hike always
returns to sea level, every valley that starts also finishes, so counting
either event works.

## Key insight that unlocked it

Count the moment a `U` step lands **exactly on 0**. That can only happen when
climbing *out* of a valley, never when coming down a mountain, so one
condition identifies each valley once.

## Approach(es)

### Single approach — `CountingValleys`

Keep `altitude`; `+1` for `U`, `−1` for `D`; count when the step was `U` and
`altitude == 0` afterwards. One pass, constant state, optimal.

## Complexity

| Approach         | Time | Space |
| ---------------- | ---- | ----- |
| Running altitude | O(n) | O(1)  |

## What tripped me up

- **Counting every time altitude goes negative** counts each *step* inside a
  valley, not each valley. A deep valley (`DDDUUU`) would score 3 instead of 1.

## Run it

```bash
cd HackerRank/Simulation/CountingValleys
dotnet run
```
