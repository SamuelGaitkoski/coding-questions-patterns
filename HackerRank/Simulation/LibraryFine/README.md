# Library Fine

- **Link:** <https://www.hackerrank.com/challenges/library-fine/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Simulation (tiered comparison)

## The problem in my own words

Given the return date and the due date, compute the fine: nothing if on time
or early; 15 per day late within the same month; 500 per month late within the
same year; a flat 10,000 for a later year.

## First-attempt notes

Checking "days late" first is the natural instinct, and wrong: a book returned
on 1 Jan 2016 that was due 31 Dec 2015 is late by a year, not early by 30 days.

## Key insight that unlocked it

Compare **from the coarsest unit down**, like comparing numbers digit by digit
from the most significant end. The year decides first. Only if the years are
equal does the month matter, and only if both are equal does the day matter. An
earlier year means no fine, however the day and month compare.

## Approach(es)

### Single approach — `LibraryFine`

`if (y1 != y2)` → `10000` or `0`; `else if (m1 != m2)` → `500·Δm` or `0`;
`else` → `15·Δd` or `0`. Constant work; nothing to optimise.

## Complexity

| Approach          | Time | Space |
| ----------------- | ---- | ----- |
| Tiered comparison | O(1) | O(1)  |

## What tripped me up

- **Early returns with "later" fields.** Returned 31 Dec 2014 for a 1 Jan 2015
  due date is early, even though the day and month are larger. The harness has
  both such traps.
- `DateTime` subtraction gives total days, which doesn't match the tiered rules
  anyway (a 2-month fine is 1000, not 15 × ~60).

## Run it

```bash
cd HackerRank/Simulation/LibraryFine
dotnet run
```
