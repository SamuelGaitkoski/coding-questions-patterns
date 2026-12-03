# The Hurdle Race

- **Link:** <https://www.hackerrank.com/challenges/the-hurdle-race/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Simulation (max reduction)

## The problem in my own words

A runner can naturally jump `k` units high, and each potion dose adds 1 unit.
How many doses are needed to clear every hurdle?

## First-attempt notes

It reads like a per-hurdle question, but the doses aren't consumed per hurdle.
One boost lasts the whole race.

## Key insight that unlocked it

If the runner clears the **tallest** hurdle, they clear them all. So the answer
is `max(height) − k`, floored at `0` (no negative doses when `k` is already
enough).

## Approach(es)

### Single approach — `HurdleRace`

`Math.Max(0, height.Max() − k)`. Finding the max needs one full pass, which is
optimal.

## Complexity

| Approach    | Time | Space |
| ----------- | ---- | ----- |
| Max − k     | O(n) | O(1)  |

## What tripped me up

- Forgetting the `max(0, …)` returns a negative dose count when the runner is
  already good enough.

## Run it

```bash
cd HackerRank/Simulation/TheHurdleRace
dotnet run
```
