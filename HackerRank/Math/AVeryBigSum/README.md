# A Very Big Sum

- **Link:** <https://www.hackerrank.com/challenges/a-very-big-sum/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math (overflow)

## The problem in my own words

Add up to 10 numbers, where each can be as large as 10¹⁰.

## First-attempt notes

It's [Simple Array Sum](../SimpleArraySum/) again, except the values no longer
fit in 32 bits. Reusing an `int` accumulator compiles and runs. It just
returns garbage.

## Key insight that unlocked it

`int.MaxValue` is about 2.1·10⁹, and even a single input exceeds it. The sum
can reach 10¹¹, so both the elements and the accumulator must be `long` (max
about 9.2·10¹⁸). The algorithm doesn't change; the type does.

## Approach(es)

### Single approach — `AVeryBigSum`

A `long` accumulator over a `long[]`. The harness also prints what an `int`
would have produced (`705032719`) to show the silent wrap-around.

## Complexity

| Approach         | Time | Space |
| ---------------- | ---- | ----- |
| `long` accumulator | O(n) | O(1)  |

## What tripped me up

- **C# overflow is silent by default.** Integer arithmetic is `unchecked`
  unless you opt in, so there's no exception, just a wrong (even negative)
  number. `checked { … }` would throw instead.

## Run it

```bash
cd HackerRank/Math/AVeryBigSum
dotnet run
```
