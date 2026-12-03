# Bill Division

- **Link:** <https://www.hackerrank.com/challenges/bon-appetit/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Simulation

## The problem in my own words

Two friends split a restaurant bill evenly, except for item `k`, which only
Brian ate. Brian tells Anna she owes `charged`. If that's exactly her share,
print `Bon Appetit`; otherwise print how much she was overcharged.

## First-attempt notes

Sum the bill, take away item `k`, halve it. That's Anna's fair share, and
everything else is a comparison.

## Key insight that unlocked it

Subtracting `bill[k]` from the total is simpler than skipping index `k` inside
the loop, and it keeps the loop a plain sum.

## Approach(es)

### Single approach — `BonAppetit`

`fair = (Σ bill − bill[k]) / 2`; return `Bon Appetit` if `charged == fair`,
else `charged − fair`. Every item must be added, so O(n) is optimal.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| Sum once | O(n) | O(1)  |

## What tripped me up

- **`k` is 0-based.** HackerRank's statement gives it as an index into the bill,
  not a 1-based item number.
- The result mixes types (a phrase or a number), so the method returns a
  string.

## Run it

```bash
cd HackerRank/Simulation/BillDivision
dotnet run
```
