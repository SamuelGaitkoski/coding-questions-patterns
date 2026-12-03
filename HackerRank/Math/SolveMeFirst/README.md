# Solve Me First

- **Link:** <https://www.hackerrank.com/challenges/solve-me-first/problem>
- **Source:** HackerRank (Easy, 1 pt)
- **Pattern:** Math

## The problem in my own words

Add two integers and return the result.

## First-attempt notes

This is HackerRank's "hello world": the point is learning how the platform
feeds input and reads output, not the arithmetic.

## Key insight that unlocked it

None needed. With inputs capped at 1000 the sum can't overflow an `int`.

## Approach(es)

### Single approach — `SolveMeFirst`

`return a + b;` There is no slower or faster version worth comparing.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| Add      | O(1) | O(1)  |

## What tripped me up

- Nothing in the logic. On HackerRank itself, forgetting to read both lines of
  input is the usual first-submission mistake.

## Run it

```bash
cd HackerRank/Math/SolveMeFirst
dotnet run
```
