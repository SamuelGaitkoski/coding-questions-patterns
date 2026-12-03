# Staircase

- **Link:** <https://www.hackerrank.com/challenges/staircase/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Strings (building output)

## The problem in my own words

Print an `n`-step staircase of `#` characters aligned to the right: the first
row has one `#` after `n − 1` spaces, the last row has `n` of them.

## First-attempt notes

Nested loops printing one character at a time work. Building each row as two
runs, spaces then hashes, is clearer and does the same work.

## Key insight that unlocked it

Row `i` is fully described by two counts: `n − i` spaces and `i` hashes.
`new string(' ', count)` creates each run in one allocation, so no
character-by-character concatenation is needed. (`"#".PadLeft(n)`-style
helpers do the same.)

## Approach(es)

### Single approach — `Staircase`

`rows[i − 1] = new string(' ', n − i) + new string('#', i)`. The output has
`n²` characters, so O(n²) is a lower bound. There's no faster version.

## Complexity

| Approach    | Time  | Space          |
| ----------- | ----- | -------------- |
| Build rows  | O(n²) | O(n²) (output) |

## What tripped me up

- **Right alignment.** Leading spaces are part of the answer. Trimming them,
  or printing hashes first, gives a left-aligned staircase that HackerRank
  rejects.

## Run it

```bash
cd HackerRank/Strings/Staircase
dotnet run
```
