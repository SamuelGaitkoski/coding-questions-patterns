# Halloween Sale

- **Link:** <https://www.hackerrank.com/challenges/halloween-sale/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Math (arithmetic series; secondary: Binary Search)

## The problem in my own words

The first game costs `p`, and each following game costs `d` less, until the
price would drop to `m` or below. After that, every game costs `m`. How many
games can I buy with `s`?

## First-attempt notes

Buying one game at a time while tracking the current price is short and
obviously right. Its cost is the number of games bought, up to `s / m` (10⁴ at
the limits), so it passes. But the price list is a textbook arithmetic
sequence, so sums of it should not need a loop.

## Key insight that unlocked it

Split the purchases into two phases:

1. **Discount phase.** Prices `p, p − d, p − 2d, …` stay above `m` for
   `K = ⌈(p − m) / d⌉` games. The first `t` of them cost
   `t·p − d·t(t − 1)/2`, which **increases with `t`**, so the largest
   affordable `t` can be binary-searched (or solved as a quadratic).
2. **Flat phase.** Only if all `K` discounted games fit, the remaining money
   buys `(s − cost(K)) / m` more.

## Approach(es)

### Basic — `HowManyGamesSimulate`

While `s ≥ price`: pay, count, and set `price = max(price − d, m)`.

### Optimal — `HowManyGamesSeries`

Compute `K`, binary-search the largest `t ≤ K` with `cost(t) ≤ s`. If `t < K`,
that's the answer; otherwise add `(s − cost(K)) / m`.

## Complexity

| Approach    | Time        | Space |
| ----------- | ----------- | ----- |
| Simulate    | O(answer)   | O(1)  |
| Series + BS | O(log K)    | O(1)  |

## What tripped me up

- **The boundary price.** A price that lands exactly on `m` belongs to the flat
  phase, so `K` counts prices **strictly above** `m`. That's
  `⌈(p − m) / d⌉`, written in integers as `(p − m + d − 1) / d`.
- `p == m` means `K = 0`: no discount phase at all.
- `t·p` and `d·t²` can exceed `int` in general, so the series uses `long`.

## Run it

```bash
cd HackerRank/Math/HalloweenSale
dotnet run
```
