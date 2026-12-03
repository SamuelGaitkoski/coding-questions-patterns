# Jumping on the Clouds: Revisited

- **Link:** <https://www.hackerrank.com/challenges/jumping-on-the-clouds-revisited/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Simulation (secondary: Math — gcd)

## The problem in my own words

`n` clouds form a circle, and some are thunderclouds. Starting on cloud 0 with
100 energy, I jump `k` clouds clockwise each time until I'm back on cloud 0.
Every jump costs 1 energy, plus 2 more for landing on a thundercloud. What
energy is left?

## First-attempt notes

Simulate with `position = (position + k) % n` until it returns to 0. A
`do … while` is the natural shape, because the first jump leaves 0 and the last
one lands back on it, and that final landing must be charged too.

## Key insight that unlocked it

Stepping by `k` around a circle of `n` visits exactly the **multiples of
`g = gcd(n, k)`**, each once, in `n / g` jumps (basic group theory on ℤₙ). So
the answer is a formula over those cells:

```
energy = 100 − n/g − 2 · (thunderclouds at 0, g, 2g, …)
```

HackerRank guarantees `n % k == 0`, which is just the special case `g = k`.
The gcd view explains *why* the loop ends and still works when `k` doesn't
divide `n`.

## Approach(es)

### Basic — `JumpingOnCloudsSimulate`

`do { position = (position + k) % n; energy −= 1 + 2·c[position]; } while (position != 0)`.

### Math view — `JumpingOnCloudsGcd`

Compute `g = gcd(n, k)`, count thunderclouds at indices `0, g, 2g, …`, and
apply the formula.

## Complexity

| Approach | Time      | Space |
| -------- | --------- | ----- |
| Simulate | O(n / g)  | O(1)  |
| Gcd      | O(n / g)  | O(1)  |

Same cost. The second version trades position tracking for a statement about
which clouds get visited, and the randomized harness checks it for arbitrary
`k`, not just divisors.

## What tripped me up

- **The landing on cloud 0 counts.** A `while (position != 0)` loop that checks
  before jumping never leaves 0. The `do … while` runs the first jump
  unconditionally and charges the final landing, including when cloud 0 is
  itself a thundercloud.

## Run it

```bash
cd HackerRank/Simulation/JumpingOnTheCloudsRevisited
dotnet run
```
