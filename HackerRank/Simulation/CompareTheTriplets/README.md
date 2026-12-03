# Compare the Triplets

- **Link:** <https://www.hackerrank.com/challenges/compare-the-triplets/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Simulation

## The problem in my own words

Alice and Bob each get three scores. Category by category, the higher score
earns its owner a point, and ties earn nothing. Return both totals.

## First-attempt notes

It's a direct translation of the rules: walk both arrays side by side.

## Key insight that unlocked it

The only detail is that a tie must award **nothing**. That needs an `else if`
for Bob rather than a plain `else`, which would hand Bob every tie.

## Approach(es)

### Single approach — `CompareTriplets`

One loop over the indices with `>` / `else if <`. There's nothing to optimise;
every category has to be compared.

## Complexity

| Approach        | Time | Space |
| --------------- | ---- | ----- |
| Lockstep walk   | O(n) | O(1)  |

## What tripped me up

- The tie rule, covered by the all-equal test case.

## Run it

```bash
cd HackerRank/Simulation/CompareTheTriplets
dotnet run
```
