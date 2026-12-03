# Beautiful Days at the Movies

- **Link:** <https://www.hackerrank.com/challenges/beautiful-days-at-the-movies/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Math (digit manipulation)

## The problem in my own words

For every day number `d` from `i` to `j`, reverse its digits (`120 → 21`). The
day is beautiful if `|d − reverse(d)|` is divisible by `k`. Count the beautiful
days.

## First-attempt notes

Reversing a number sounds like a string job: `ToString`, reverse the chars,
`Parse` back. It's correct, and `Parse` even drops the leading zeros that
appear when the original ends in `0`. But it's three allocations and a parse
per day for something integer arithmetic does directly.

## Key insight that unlocked it

A number's digits can be popped from the right with `% 10` / `/ 10` and pushed
onto another number with `* 10 +`. That builds the reversal in place:
`reversed = reversed · 10 + x % 10`. Trailing zeros of `x` become leading
zeros of `reversed`, which in arithmetic simply vanish.

## Approach(es)

### Basic — `BeautifulDaysStrings`

`d.ToString()` → `char[]` → `Array.Reverse` → `int.Parse`, then test the
difference.

### Better — `BeautifulDaysArithmetic`

Digit-pop loop to reverse, same test.

## Complexity

| Approach   | Time                 | Space            |
| ---------- | -------------------- | ---------------- |
| Strings    | O((j − i) · digits)  | O(digits) / day  |
| Arithmetic | O((j − i) · digits)  | O(1)             |

Same big-O. The improvement is constant factors and zero garbage, which matters
in tight loops. There's no known shortcut that avoids visiting every day.

## What tripped me up

- **Negative differences.** `d − reverse(d)` is negative for days like `12`
  (`12 − 21 = −9`). C#'s `%` keeps the sign, but a remainder of `0` is still `0`,
  so the test is correct either way. `Abs` mirrors the statement and avoids
  surprises if the check ever changes to anything other than `== 0`.
- **Trailing zeros.** `reverse(120)` is `21`, not `021`. Both versions get that
  for free (`Parse` drops leading zeros, arithmetic never creates them).

## Run it

```bash
cd HackerRank/Math/BeautifulDaysAtTheMovies
dotnet run
```
