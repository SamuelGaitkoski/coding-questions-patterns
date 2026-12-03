# Chocolate Feast

- **Link:** <https://www.hackerrank.com/challenges/chocolate-feast/problem>
- **Source:** HackerRank (Easy, 25 pts)
- **Pattern:** Math

## The problem in my own words

Bars cost `c`, I have `n` money, and the shop swaps `m` wrappers for a free
bar, whose wrapper I can also trade in. How many bars do I eat in total?

## First-attempt notes

Simulating trade rounds is natural: trade every full batch of `m` wrappers,
then carry the new wrappers plus the leftovers into the next round. The rounds
shrink geometrically, so it's already fast. The question is whether the loop is
needed at all.

## Key insight that unlocked it

Track the wrapper count instead of the rounds. Each trade gives up `m`
wrappers and returns one, a **net loss of `m − 1`**. I can keep trading while I
have `≥ m`, and the bar from the final trade leaves me at least one wrapper. So
starting from `b` wrappers, the number of trades is the largest `k` with
`b − k·(m − 1) ≥ 1`, which is `k = (b − 1) / (m − 1)`.

Total = `b + (b − 1) / (m − 1)` where `b = n / c`.

## Approach(es)

### Basic — `ChocolateFeastSimulate`

`eaten = wrappers = n / c`; while `wrappers ≥ m`: `traded = wrappers / m`,
`eaten += traded`, `wrappers = wrappers % m + traded`.

### Optimal — `ChocolateFeastFormula`

`b = n / c`; return `0` if `b == 0`, else `b + (b − 1) / (m − 1)`.

## Complexity

| Approach | Time            | Space |
| -------- | --------------- | ----- |
| Simulate | O(log_m (n/c))  | O(1)  |
| Formula  | O(1)            | O(1)  |

## What tripped me up

- **`b = 0`.** `(0 − 1) / (m − 1)` is `0` in C# because integer division
  truncates toward zero, so it happens to work. An explicit guard makes the
  intent clear rather than relying on that.
- The harness checks the formula against the simulation for every
  `n ≤ 60, c ≤ 10, m ≤ 10`.

## Run it

```bash
cd HackerRank/Math/ChocolateFeast
dotnet run
```
