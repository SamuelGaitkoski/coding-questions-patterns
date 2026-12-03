# Between Two Sets

- **Link:** <https://www.hackerrank.com/challenges/between-two-sets/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Math (GCD / LCM)

## The problem in my own words

Count the integers `x` that are a multiple of **every** number in `a` and a
divisor of **every** number in `b`.

## First-attempt notes

`x` can't be smaller than the largest `a` or bigger than the smallest `b`, so
the first version tests every integer in `[max(a), min(b)]` against both arrays.
With values capped at 100 that passes easily, but the cost scales with the
values, not with the input size.

## Key insight that unlocked it

The two conditions compress into two numbers:

- `x` is a multiple of every `a[i]` ⇔ `x` is a multiple of **`L = lcm(a)`**.
- `x` divides every `b[j]` ⇔ `x` divides **`G = gcd(b)`**.

So `x = L · d` where `L · d` divides `G`, i.e. `d` divides `G / L`. The answer is
the **number of divisors of `G / L`** (or 0 if `L` doesn't divide `G`).

## Approach(es)

### Brute force — `GetTotalXBruteForce`

Loop `x` from `max(a)` to `min(b)` and check `All` divisibility both ways.

### Optimal — `GetTotalXGcdLcm`

Fold `lcm` over `a` (stopping early once it exceeds `min(b)`), fold `gcd` over
`b`, then count divisors of `G / L` by trial division up to `√(G / L)`.

## Complexity

| Approach    | Time                                  | Space |
| ----------- | ------------------------------------- | ----- |
| Brute force | O((min b − max a) · (n + m))          | O(1)  |
| GCD / LCM   | O((n + m) · log V + √(G / L))         | O(1)  |

## What tripped me up

- **LCM overflow.** `lcm(x, y) = x / gcd · y`. Dividing before multiplying, and
  bailing out as soon as `L > min(b)`, keeps the value small.
- Counting divisor pairs: `d` and `q / d` are two divisors unless `d² = q`.

## Run it

```bash
cd HackerRank/Math/BetweenTwoSets
dotnet run
```
