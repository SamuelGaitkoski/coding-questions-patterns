# Day of the Programmer

- **Link:** <https://www.hackerrank.com/challenges/day-of-the-programmer/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Math (calendar arithmetic)

## The problem in my own words

Give the date of the 256th day of a year between 1700 and 2700, in Russia's
calendar. That was Julian up to 1917 (every 4th year is leap) and Gregorian from
1919 (century years leap only if divisible by 400). In 1918 the switch skipped
February 1–13, so that February had only 15 days.

## First-attempt notes

`DateTime` can't help: .NET uses the proleptic Gregorian calendar, which gives
the wrong answer for Julian years like 1800 and knows nothing about 1918. Walking
through the month lengths by hand is reliable, and February's length is the
only thing that varies.

## Key insight that unlocked it

Only February changes, and the 256th day always falls in September. Jan–Aug
except February is `215` days, so in a normal year `256 − 215 − 28 = 13`, which
gives **13.09**. A leap year has one more day before it: **12.09**. 1918 loses
13 February days: **26.09**. The whole problem reduces to "which leap rule
applies to this year".

## Approach(es)

### Basic — `DayOfProgrammerMonths`

Month-length table with February from the calendar rules; subtract months from
256 until the remainder fits.

### Optimal — `DayOfProgrammerFormula`

`1918` → `26.09.1918`; leap → `12.09.yyyy`; otherwise `13.09.yyyy`.

## Complexity

| Approach | Time  | Space |
| -------- | ----- | ----- |
| Months   | O(12) | O(1)  |
| Formula  | O(1)  | O(1)  |

## What tripped me up

- **Century years before 1918.** 1700, 1800 and 1900 are leap under the Julian
  rule even though they aren't in the Gregorian one. Using a single Gregorian
  check fails sample 2 (1800).
- 1918 is neither rule. It needs its own case before the leap test.

## Run it

```bash
cd HackerRank/Math/DayOfTheProgrammer
dotnet run
```
