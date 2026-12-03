# Apple and Orange

- **Link:** <https://www.hackerrank.com/challenges/apple-and-orange/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Simulation

## The problem in my own words

A house covers positions `s..t`. An apple tree at `a` and an orange tree at `b`
drop fruit at given distances (negative = left of the tree). Count how many
apples and how many oranges land on the house.

## First-attempt notes

Turn each relative distance into an absolute position (`tree + d`) and check
it against the house's range.

## Key insight that unlocked it

Both counts are the same computation with a different tree, so one helper
(`OnHouse(tree, distances)`) avoids writing the range check twice. The range is
**inclusive** on both ends.

## Approach(es)

### Single approach — `CountApplesAndOranges`

`distances.Count(d => s ≤ tree + d ≤ t)` for each tree. Each fruit must be
checked once, so there's no faster version.

## Complexity

| Approach       | Time     | Space |
| -------------- | -------- | ----- |
| Range check    | O(m + n) | O(1)  |

## What tripped me up

- **Inclusive bounds.** A fruit landing exactly on `s` or `t` counts, and the
  edge test case checks both ends.

## Run it

```bash
cd HackerRank/Simulation/AppleAndOrange
dotnet run
```
