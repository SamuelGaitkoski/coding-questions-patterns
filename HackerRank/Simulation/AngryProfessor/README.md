# Angry Professor

- **Link:** <https://www.hackerrank.com/challenges/angry-professor/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Simulation (counting with early exit)

## The problem in my own words

Arrival times are relative to the start of class (`≤ 0` is on time). If fewer
than `k` students are on time, class is cancelled. Answer `YES` if it's
cancelled and `NO` if it isn't.

## First-attempt notes

Count the on-time students and compare with `k`. The answer polarity is the
trap: `YES` means *cancelled*, which is the opposite of "enough students
came".

## Key insight that unlocked it

As soon as the `k`-th on-time student is found, the outcome is decided. Stopping
there is a small, free improvement in the common case, though the worst case is
still a full scan.

## Approach(es)

### Single approach — `AngryProfessor`

Count `arrival <= 0`; return `NO` the moment the count reaches `k`; return
`YES` if the loop ends first.

## Complexity

| Approach                  | Time | Space |
| ------------------------- | ---- | ----- |
| Count with early exit     | O(n) | O(1)  |

## What tripped me up

- **`0` is on time.** It's `<= 0`, not `< 0`.
- **Answer polarity:** `YES` = cancelled.

## Run it

```bash
cd HackerRank/Simulation/AngryProfessor
dotnet run
```
