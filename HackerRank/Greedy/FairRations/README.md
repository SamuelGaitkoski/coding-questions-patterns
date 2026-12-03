# Fair Rations

- **Link:** <https://www.hackerrank.com/challenges/fair-rations/problem>
- **Source:** HackerRank (Easy, 25 pts)
- **Pattern:** Greedy (parity)

## The problem in my own words

People stand in a line holding some loaves each. Every handout gives one loaf
to a person **and** one to a neighbour. Using as few loaves as possible, make
everyone's count even, or report `NO` if that's impossible.

## First-attempt notes

Walking left to right suggests a greedy rule: if person `i` is odd, the only
neighbour who can still fix them without undoing earlier work is `i + 1`, so
give to both. At the end, the last person is either even (success) or odd
(impossible). That's correct, but it mutates a copy of the array and doesn't
explain *why* or *how many*.

## Key insight that unlocked it

Only **parity** matters, and every handout adds exactly **2** loaves:

- The total's parity never changes, so an **odd total** (an odd number of odd
  people) is impossible.
- Otherwise the greedy pairs odd people up in order, 1st with 2nd and 3rd with
  4th. Fixing a pair at positions `p < q` pushes the "oddness" from `p` to `q`
  one step at a time, `q − p` handouts of 2 loaves each.

So the answer is `Σ 2·(q − p)` over consecutive odd pairs, read straight from
positions with no simulation.

## Approach(es)

### Basic — `FairRationsSimulate`

Copy the array; for `i = 0..n−2`, if odd, increment `b[i]` and `b[i + 1]` and
add 2. Check the last element.

### Optimal — `FairRationsParityPairs`

Scan once, keeping the index of an "open" odd person. The next odd person
closes the pair and adds `2·(i − open)`. If a pair is still open at the end,
return `NO`.

## Complexity

| Approach     | Time | Space |
| ------------ | ---- | ----- |
| Simulate     | O(n) | O(n)  |
| Parity pairs | O(n) | O(1)  |

## What tripped me up

- **Why greedy is optimal:** person `i`'s parity can only be fixed by handouts
  at `(i−1, i)` or `(i, i+1)`. Once everyone to the left is settled, the move is
  forced, so there's no choice to get wrong.
- The answer counts **loaves** (2 per handout), not handouts.

## Run it

```bash
cd HackerRank/Greedy/FairRations
dotnet run
```
