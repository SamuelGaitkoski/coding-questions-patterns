# Grading Students

- **Link:** <https://www.hackerrank.com/challenges/grading/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math (modulo rounding)

## The problem in my own words

For each grade: if it's 38 or more and the next multiple of 5 is less than 3
away, round up to that multiple. Grades below 38 are failing and stay as they
are.

## First-attempt notes

The rule reads like a lookup ("73 → 75, 67 → 67") but it's really one modulo
expression plus a cut-off.

## Key insight that unlocked it

The distance to the next multiple of 5 is `5 − grade % 5`. Wrapping it in
another `% 5` makes it `0` for grades already on a multiple, so they never get
pushed up by 5. Round up only when that gap is `< 3`.

Why 38? It's the smallest grade that can round up to 40. Anything lower would
stay below 40 and still fail, so the rule leaves it alone.

## Approach(es)

### Single approach — `GradingStudents`

Map each grade through `Round`: return it unchanged below 38, otherwise add the
gap if it's 1 or 2. One pass, nothing to optimise.

## Complexity

| Approach      | Time | Space |
| ------------- | ---- | ----- |
| Per-grade map | O(n) | O(n)  |

## What tripped me up

- **Multiples of 5.** Without the outer `% 5`, `40` gives a gap of `5`. That's
  harmless here (5 is not < 3), but it's a latent bug if the threshold changes.
- **37 vs 38.** 37 would round to 40 under the gap rule, but it's below the
  cut-off, so it stays 37. The harness pins both sides of the boundary.

## Run it

```bash
cd HackerRank/Math/GradingStudents
dotnet run
```
