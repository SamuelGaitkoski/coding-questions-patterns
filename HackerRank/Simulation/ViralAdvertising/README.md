# Viral Advertising

- **Link:** <https://www.hackerrank.com/challenges/strange-advertising/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Simulation

## The problem in my own words

On day 1 an ad reaches 5 people. Each day, half of the people reached (rounded
down) like it, and each person who liked it shares it with 3 people the next
day. How many likes are there in total after `n` days?

## First-attempt notes

The growth looks geometric (×3/2 per day), so I wondered about a closed form,
but the **floor** each day makes the sequence drift from any clean formula
(5, 6, 9, 12, 18, 27, 40, …).

## Key insight that unlocked it

There's no trick to find; the right move is to simulate faithfully. Each day
depends only on the previous day's `shared` count, so two integers of state are
enough, and with `n ≤ 50` the loop is instant.

## Approach(es)

### Single approach — `ViralAdvertising`

`liked = shared / 2`, `cumulative += liked`, `shared = liked · 3`, repeated `n`
times.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| Simulate | O(n) | O(1)  |

## What tripped me up

- **It's closer to overflow than it looks.** At `n = 50` the total is
  2,068,789,129, about 96% of `int.MaxValue`. `int` is fine for the stated
  limit, but `n = 51` would overflow, so a `long` is the safer choice if the
  limit ever grows. (I first guessed the `n = 50` value wrong in the test, and
  checking it independently is what surfaced this.)
- **Order of updates.** Tomorrow's audience is `liked · 3`, not `shared · 3`;
  updating `shared` before computing `liked` mixes up the days.

## Run it

```bash
cd HackerRank/Simulation/ViralAdvertising
dotnet run
```
