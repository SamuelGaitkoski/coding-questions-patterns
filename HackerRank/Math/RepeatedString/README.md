# Repeated String

- **Link:** <https://www.hackerrank.com/challenges/repeated-string/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Math (secondary: Strings)

## The problem in my own words

A short string `s` is repeated forever. Count the `'a'`s in the first `n`
characters, where `n` can be as large as 10¹².

## First-attempt notes

Building the string is obviously out at 10¹² characters. Walking it virtually
with `s[i % |s|]` avoids the memory but still loops 10¹² times.

## Key insight that unlocked it

The first `n` characters split into **`n / |s|` complete copies** of `s` plus a
**prefix of length `n % |s|`**. Every complete copy has the same number of
`'a'`s, so it's one multiplication plus a count over the leftover prefix.

## Approach(es)

### Brute force — `RepeatedStringWalk`

Loop `i = 0 … n − 1`, checking `s[i % |s|]`.

### Optimal — `RepeatedStringCount`

One pass over `s` counts `'a'` in the whole string and in its first
`n % |s|` characters, then returns `copies · perCopy + inPrefix`.

## Complexity

| Approach    | Time  | Space |
| ----------- | ----- | ----- |
| Walk        | O(n)  | O(1)  |
| Count       | O(\|s\|) | O(1)  |

## What tripped me up

- The answer itself can be 10¹², so the count must be a `long`.
- `n` can be smaller than `|s|`. Then there are zero full copies and only the
  prefix counts, which the formula already handles.

## Run it

```bash
cd HackerRank/Math/RepeatedString
dotnet run
```
