# The Time in Words

- **Link:** <https://www.hackerrank.com/challenges/the-time-in-words/problem>
- **Source:** HackerRank (Medium, 25 pts)
- **Pattern:** Strings

## The problem in my own words

Given an hour `h` (1–12) and minutes `m` (0–59), write the time in English:
`o' clock` on the hour, `past` up to and including half past, and `to` the
**next** hour after that, with `quarter`, `half` and the singular
`one minute` as special cases.

## First-attempt notes

It's pure case analysis, so the first version is a word table for 1–29 and a
chain of `if`s. It works, but "past" and "to" duplicate each other, and the
table is 30 hand-typed strings where one typo hides until that exact minute is
tested.

## Key insight that unlocked it

"To" is just "past", measured backwards from the **next** hour: `m` minutes
*to* means `60 − m` minutes before `h + 1`. Folding that up front leaves one
phrase builder for `1 ≤ minutes ≤ 29`. And numbers up to 29 can be **composed**
from three small tables (ones, teens, "twenty"), so there's no long list to
get wrong.

## Approach(es)

### Basic — `TimeInWordsTable`

A 30-entry word table, then explicit branches: `0`, `1`, `15`, `< 30`, `30`,
`45`, `59`, otherwise `words[60 − m] minutes to next`.

### Better — `TimeInWordsComposed`

Handle `o' clock` and `half past`, then fold: `past = m < 30`,
`minutes = past ? m : 60 − m`, `hour = past ? h : h % 12 + 1`. Pick
`quarter` / `one minute` / `N minutes`, and finish with `past`/`to`.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| Table    | O(1) | O(1)  |
| Composed | O(1) | O(1)  |

Both are constant time. The difference is how much logic is duplicated and how
much data is hand-typed. The harness checks all 720 times against each other.

## What tripped me up

- **The 12 → 1 wrap.** `12:40` is "twenty minutes to **one**", so the next hour
  is `h % 12 + 1`, not `h + 1`.
- **Singular minute.** `1` and `59` say "minute", not "minutes".
- The exact spacing in `o' clock` (with the space) is what HackerRank expects.

## Run it

```bash
cd HackerRank/Strings/TheTimeInWords
dotnet run
```
