# Breaking the Records

- **Link:** <https://www.hackerrank.com/challenges/breaking-best-and-worst-records/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Simulation (running min / max)

## The problem in my own words

Game by game, a player's score is compared with their season best and worst so
far. Count how often each record is broken. The first game sets both records
without counting as a break.

## First-attempt notes

Track the running maximum and minimum. That's the whole problem, and it's the
same "carry state forward" idea behind many streaming algorithms.

## Key insight that unlocked it

- Records start at **the first game**, not at 0 or `int.MaxValue`. Starting the
  max at 0 would count game 1 as a "break".
- Breaking means **strictly** better. Tying the record changes nothing.

## Approach(es)

### Single approach — `BreakingRecords`

Initialise `high = low = scores[0]`, then for each later game compare with `>`
and `<`, updating the record and its counter. One pass is optimal.

## Complexity

| Approach            | Time | Space |
| ------------------- | ---- | ----- |
| Running min / max   | O(n) | O(1)  |

## What tripped me up

- Using `>=` would count ties as breaks. The `[5, 5, 5]` test case guards
  against it.

## Run it

```bash
cd HackerRank/Simulation/BreakingTheRecords
dotnet run
```
