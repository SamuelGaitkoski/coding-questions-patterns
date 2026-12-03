# Find Digits

- **Link:** <https://www.hackerrank.com/challenges/find-digits/problem>
- **Source:** HackerRank (Easy, 25 pts)
- **Pattern:** Math (digit manipulation)

## The problem in my own words

Look at each digit of `n` and count how many of them divide `n` with no
remainder. Zeros never count, and a digit that appears twice is counted twice.

## First-attempt notes

Converting to a string and looping over the characters works. Peeling digits
arithmetically does the same with no allocation, the same technique as
[Beautiful Days at the Movies](../BeautifulDaysAtTheMovies/).

## Key insight that unlocked it

Two things have to be kept apart: a **working copy** that's destroyed while
extracting digits (`rest /= 10`), and the **original `n`** used in the
divisibility test. Mixing them up tests digits against a shrinking number.

## Approach(es)

### Single approach — `FindDigits`

`for (rest = n; rest > 0; rest /= 10)`: take `digit = rest % 10`, skip `0`, test
`n % digit == 0`. There's no asymptotically better method; the digits must be
examined.

## Complexity

| Approach    | Time     | Space |
| ----------- | -------- | ----- |
| Digit peel  | O(log n) | O(1)  |

## What tripped me up

- **Division by zero.** A `0` digit must be skipped *before* computing
  `n % digit`, or it throws.

## Run it

```bash
cd HackerRank/Math/FindDigits
dotnet run
```
