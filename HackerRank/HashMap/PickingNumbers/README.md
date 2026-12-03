# Picking Numbers

- **Link:** <https://www.hackerrank.com/challenges/picking-numbers/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** HashMap (frequency counting)

## The problem in my own words

Choose as many numbers as possible from the array (any order, not necessarily
contiguous) so that every two chosen numbers differ by at most `1`. Return how
many can be chosen.

## First-attempt notes

"Any two differ by ≤ 1" sounds like checking pairs. Thinking about it as a
range of values instead: if the smallest chosen value is `v`, everything chosen
must be `v` or `v + 1`. So for each candidate `v`, count the elements equal to
`v` or `v + 1`. Doing that per element is quadratic.

## Key insight that unlocked it

Since only the **counts** of `v` and `v + 1` matter, count every value once up
front. Then the answer is `max over v of freq[v] + freq[v + 1]`. Values are
bounded (`< 100`), so an array beats a dictionary.

## Approach(es)

### Brute force — `PickingNumbersBruteForce`

For each element `v`, scan the array counting `x == v || x == v + 1`.

### Optimal — `PickingNumbersFrequency`

Build `freq[0..101]` and take the best adjacent-pair sum.

## Complexity

| Approach    | Time      | Space |
| ----------- | --------- | ----- |
| Brute force | O(n²)     | O(1)  |
| Frequency   | O(n + V)  | O(V)  |

## What tripped me up

- **Subset, not subarray.** The name suggests contiguity, but the examples
  pick scattered elements, so sorting or a sliding window over positions is
  unnecessary.
- Sizing the array with one spare slot means `freq[v + 1]` never needs a bounds
  check.

## Run it

```bash
cd HackerRank/HashMap/PickingNumbers
dotnet run
```
