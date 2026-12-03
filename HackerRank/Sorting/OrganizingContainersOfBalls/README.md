# Organizing Containers of Balls

- **Link:** <https://www.hackerrank.com/challenges/organizing-containers-of-balls/problem>
- **Source:** HackerRank (Medium, 30 pts)
- **Pattern:** Sorting (secondary: HashMap)

## The problem in my own words

There are `n` containers and `n` ball types; `container[i][j]` is how many balls
of type `j` sit in container `i`. One move swaps two balls between two
containers. Can I end up with every container holding only one type (and every
type in only one container)?

## First-attempt notes

I first thought about simulating swaps or matching types to containers greedily.
Both get complicated fast. The trick is to stop thinking about *moves* and look
at what a swap **can't** change.

## Key insight that unlocked it

A swap moves one ball out and one ball in, so it preserves:

- the **number of balls in each container** (row sums), and
- the **number of balls of each type** (column sums).

At the end, container `i` holds every ball of some type `t`, so its size must
equal that type's total. Arrangement is possible **iff the multiset of row sums
equals the multiset of column sums**. Swaps are free, so any such matching is
reachable.

## Approach(es)

### Basic — `OrganizingContainersSort`

Compute row sums and column sums, sort both, compare them.

### Optimal — `OrganizingContainersHashMap`

Compare the multisets without sorting: `+1` for each row sum, `−1` for each
column sum in a dictionary. Every entry must cancel to zero.

## Complexity

| Approach | Time            | Space |
| -------- | --------------- | ----- |
| Sort     | O(n² + n log n) | O(n)  |
| HashMap  | O(n²)           | O(n)  |

Reading the `n × n` matrix dominates both, so the HashMap version only drops
the `n log n` term. The real win is the invariant, not the data structure.

## What tripped me up

- **Overflow.** Counts go up to 10⁹ and a row has up to 100 of them, so sums
  must be `long`.
- Comparing **sets** instead of **multisets** is wrong: two containers of size 3
  need two types with 3 balls each.

## Run it

```bash
cd HackerRank/Sorting/OrganizingContainersOfBalls
dotnet run
```
