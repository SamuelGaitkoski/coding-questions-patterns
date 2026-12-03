# Time Conversion

- **Link:** <https://www.hackerrank.com/challenges/time-conversion/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Strings (fixed-format parsing)

## The problem in my own words

Turn a 12-hour clock time like `07:05:45PM` into 24-hour military time,
`19:05:45`. The edge cases are the two 12 o'clocks: `12:xx:xxAM` is `00:xx:xx`,
and `12:xx:xxPM` stays `12:xx:xx`.

## First-attempt notes

`DateTime.ParseExact` with `"hh:mm:sstt"` and formatting with `"HH:mm:ss"` does
it in one line, and it handles both 12 o'clocks for me. But it's heavy
machinery for a string whose layout never changes, and it depends on culture
settings for the AM/PM designator.

## Key insight that unlocked it

Only the **hour** changes; minutes and seconds are copied through. And the
hour mapping is one expression:

```
hour24 = hour % 12 + (PM ? 12 : 0)
```

`% 12` sends 12 to 0, which makes midnight `00` and, after adding 12, noon `12`.
Both edge cases fall out of the arithmetic instead of needing `if`s.

## Approach(es)

### Basic — `TimeConversionDateTime`

`DateTime.ParseExact(s, "hh:mm:sstt", InvariantCulture).ToString("HH:mm:ss", InvariantCulture)`.

### Better — `TimeConversionArithmetic`

Read the two hour digits, check `s[8]` for `P`, apply the formula, and append
the untouched `":mm:ss"` slice.

## Complexity

| Approach   | Time | Space |
| ---------- | ---- | ----- |
| DateTime   | O(1) | O(1)  |
| Arithmetic | O(1) | O(1)  |

Both are constant time on a 10-character input. The second has no culture
dependence and no parsing overhead, and the harness checks both against all
86,400 seconds of the day.

## What tripped me up

- **The two 12 o'clocks.** Adding 12 for PM without the `% 12` turns noon into
  `24`. Leaving AM alone turns midnight into `12`.
- **Culture.** Without `InvariantCulture`, `ParseExact` can reject `AM`/`PM` on
  machines whose locale uses different designators.

## Run it

```bash
cd HackerRank/Strings/TimeConversion
dotnet run
```
