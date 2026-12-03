# Strange Counter

- **Link:** <https://www.hackerrank.com/challenges/strange-code/problem>
- **Source:** HackerRank (Easy, 30 pts)
- **Pattern:** Math (geometric cycles)

## The problem in my own words

A counter shows `3` at time `1` and counts down once per second. After it
shows `1`, it restarts at **double** the previous starting value: `3, 6, 12, …`.
What does it show at time `t` (up to 10¹²)?

## First-attempt notes

Simulating second by second is easy and makes a good oracle, but 10¹² ticks
won't finish.

## Key insight that unlocked it

Don't step through seconds, step through **cycles**. A cycle that starts at
value `v` lasts exactly `v` seconds, and the next one is twice as long. So
cycles start at times `1, 4, 10, 22, …` and only about `log₂(t)` of them come
before `t`. Once `t` falls inside a cycle that began at time `start` with
length `L`, the display is `L − (t − start)`.

## Approach(es)

### Brute force — `StrangeCounterSimulate`

Tick from `1` to `t`: decrement, or restart at double when the value is `1`.

### Optimal — `StrangeCounterCycles`

`start = 1, length = 3`; while `t ≥ start + length`, advance
`start += length; length *= 2`. Return `length − (t − start)`.

## Complexity

| Approach | Time     | Space |
| -------- | -------- | ----- |
| Simulate | O(t)     | O(1)  |
| Cycles   | O(log t) | O(1)  |

(A closed form exists, since cycle `k` starts at `3·2ᵏ − 2`, but it needs
floating-point logs. The loop is exact and only ~40 iterations at 10¹².)

## What tripped me up

- **Boundary times.** Time `start + length` is the *first* second of the next
  cycle, hence `>=` in the loop condition. The sweep `t = 1..5000` against the
  simulation pins this down.
- Values exceed 32 bits (`t = 10¹²` → 649,267,441,662), so everything is `long`.

## Run it

```bash
cd HackerRank/Math/StrangeCounter
dotnet run
```
