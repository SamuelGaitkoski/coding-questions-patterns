# Plus Minus

- **Link:** <https://www.hackerrank.com/challenges/plus-minus/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math (ratios and formatting)

## The problem in my own words

Report what fraction of the array is positive, negative and zero, each printed
with six digits after the decimal point.

## First-attempt notes

Counting is trivial. The two classic slips are both about types and formatting,
not logic.

## Key insight that unlocked it

- **Integer division truncates.** `3 / 6` is `0` in C#. At least one operand
  must be a `double` before dividing.
- **Formatting is culture-sensitive.** `ToString("F6")` prints `0,500000` on a
  machine with a European locale. Passing `CultureInfo.InvariantCulture` pins
  the `.` separator.

## Approach(es)

### Single approach — `PlusMinus`

One pass counting `> 0`, `< 0` and `== 0`, then three `double` divisions
formatted with `"F6"` in the invariant culture. Every element must be
classified, so there's no faster version.

## Complexity

| Approach   | Time | Space |
| ---------- | ---- | ----- |
| Count pass | O(n) | O(1)  |

## What tripped me up

- The locale issue doesn't show up on an English-locale machine, so it's easy
  to ship and hard to notice.
- `F6` rounds (`2/3 → 0.666667`) rather than truncating, which is what
  HackerRank expects.

## Run it

```bash
cd HackerRank/Math/PlusMinus
dotnet run
```
