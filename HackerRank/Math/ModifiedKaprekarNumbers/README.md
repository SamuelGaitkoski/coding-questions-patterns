# Modified Kaprekar Numbers

- **Link:** <https://www.hackerrank.com/challenges/kaprekar-numbers/problem>
- **Source:** HackerRank (Easy, 30 pts)
- **Pattern:** Math (digit manipulation)

## The problem in my own words

A `d`-digit number `n` qualifies if `n²`, split into its last `d` digits (right
part) and whatever is left in front (left part, possibly empty = 0), gives two
pieces that **add up to `n`**. Example: `45² = 2025 → 20 + 25 = 45`. List all
qualifying numbers in `[p, q]`, or print `INVALID RANGE` if there are none.

## First-attempt notes

The definition is phrased in digits, so strings are the natural first tool:
`ToString`, `Substring`, `Parse`. It works, and it was a good way to get the edge
cases right (empty left part, right part with leading zeros), but it allocates
several strings per number.

## Key insight that unlocked it

Cutting a number's last `d` decimal digits is just **division and modulo by
`10^d`**: left = `n² / 10^d`, right = `n² % 10^d`. Leading zeros in the right
part disappear naturally (`99² = 9801 → 98 + 01`), and an empty left part is
simply `0`. Since `n` increases, `10^d` only needs updating when `n` reaches the
next power of ten.

## Approach(es)

### Basic — `KaprekarNumbersStrings`

For each `n`: `d = n.ToString().Length`, split `(n·n).ToString()` with
`Substring`, parse both halves (empty → 0), compare the sum.

### Optimal — `KaprekarNumbersArithmetic`

Track `pow = 10^d`; for each `n`, check `n² / pow + n² % pow == n`.

## Complexity

| Approach   | Time                         | Space |
| ---------- | ---------------------------- | ----- |
| Strings    | O((q − p) · d) + allocations | O(d)  |
| Arithmetic | O(q − p)                     | O(1)  |

## What tripped me up

- **`n²` overflows `int`** for `n > 46340` (`q` goes to 10⁵), so the square is a
  `long`.
- The **right part has exactly `d` digits** (that of `n`), not "half of `n²`".
  For `n = 1`, `1² = 1` splits into `0 + 1`.

## Run it

```bash
cd HackerRank/Math/ModifiedKaprekarNumbers
dotnet run
```
