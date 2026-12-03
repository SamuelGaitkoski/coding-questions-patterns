# Extra Long Factorials

- **Link:** <https://www.hackerrank.com/challenges/extra-long-factorials/problem>
- **Source:** HackerRank (Medium, 20 pts)
- **Pattern:** Math (big-number arithmetic)

## The problem in my own words

Print `n!` for `1 ≤ n ≤ 100`. The catch is size: `20!` is the largest factorial
that fits in a signed 64-bit integer, and `100!` has 158 digits.

## First-attempt notes

A `long` loop works up to 20 and then silently overflows, giving wrong answers
rather than an error. In C# the quick fix is `BigInteger`, but the problem is
really asking whether I know *how* big numbers are multiplied. That's what C/C++
solutions have to write by hand.

## Key insight that unlocked it

Store the number as an array of chunks ("limbs") and multiply it the way it's
done on paper: each chunk times the factor, plus the carry from the chunk
below. Using chunks of **9 decimal digits** (base 10⁹) instead of single digits
makes the array 9× shorter, and the arithmetic stays safe because
`(10⁹ − 1) · 100 + carry` fits comfortably in a `long`.

## Approach(es)

### Basic — `ExtraLongFactorialsBigInteger`

`BigInteger result = 1; for i in 2..n: result *= i`. Correct and idiomatic C#.

### Without a library — `ExtraLongFactorialsLimbs`

Limbs are stored least-significant first. For each factor, sweep the limbs with
a carry, then append new limbs while the carry is non-zero. To print, write the
top limb plainly and every other limb **zero-padded to 9 digits**.

## Complexity

`d` is the number of digits in `n!` (`d = 158` for `n = 100`).

| Approach   | Time        | Space    |
| ---------- | ----------- | -------- |
| BigInteger | O(n · d)    | O(d)     |
| Limbs      | O(n · d / 9)| O(d / 9) |

The two have the same asymptotic shape: BigInteger also uses word-sized limbs
internally. The hand-rolled version is about showing the mechanism.

## What tripped me up

- **Zero padding.** A limb value of `5` in the middle of the number really means
  `000000005`. Printing it as `5` drops digits. `ToString("D9")` fixes that, but
  must *not* be applied to the most significant limb.
- Overflow is silent in C# by default (`unchecked`), so a `long` attempt doesn't
  crash. It just prints a wrong number for `n ≥ 21`.

## Run it

```bash
cd HackerRank/Math/ExtraLongFactorials
dotnet run
```
