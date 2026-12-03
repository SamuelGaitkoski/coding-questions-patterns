# Equalize the Array

- **Link:** <https://www.hackerrank.com/challenges/equality-in-a-array/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** HashMap (frequency counting)

## The problem in my own words

Delete as few elements as possible so that everything left is the same value.
Return the number of deletions.

## First-attempt notes

At first this sounds like trying each target value and counting what has to go.
But "what has to go" is everything that isn't the target, so the best target
is simply the one that appears most often.

## Key insight that unlocked it

Answer = `n − (frequency of the most common value)`. The problem reduces to
**finding the maximum frequency**. Sorting finds it as the longest run of equal
neighbours; a hash map finds it in one pass without reordering anything.

## Approach(es)

### Basic — `EqualizeArraySort`

Sort a copy; walk it tracking the current run length and the longest run.

### Optimal — `EqualizeArrayCount`

`Dictionary<int, int>` of counts, updating the running max as each count grows.

## Complexity

| Approach | Time       | Space |
| -------- | ---------- | ----- |
| Sort     | O(n log n) | O(n)  |
| Count    | O(n)       | O(d)  |

(`d` = distinct values. With HackerRank's `1..100` values a plain `int[101]`
works too.)

## What tripped me up

- Nothing deep. The trap is over-thinking it into a search over targets when
  the target is forced to be the mode.

## Run it

```bash
cd HackerRank/HashMap/EqualizeTheArray
dotnet run
```
