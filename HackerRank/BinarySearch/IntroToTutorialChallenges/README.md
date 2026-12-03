# Intro to Tutorial Challenges

- **Link:** <https://www.hackerrank.com/challenges/tutorial-intro/problem>
- **Source:** HackerRank (Easy, 30 pts)
- **Pattern:** Binary Search

## The problem in my own words

Given a sorted array and a value `V` that appears in it exactly once, return
the index of `V`.

## First-attempt notes

A linear scan finds it, and with `n ≤ 1000` it's instant. But it throws away
the one piece of structure the problem hands over: the array is **sorted**.

## Key insight that unlocked it

In a sorted array, comparing `V` with the middle element tells me which **half**
can't contain it. Halving the range each step takes `log₂ n` comparisons: 10
for a thousand elements, 20 for a million. This is the canonical binary search
template the other BinarySearch problems build on.

## Approach(es)

### Basic — `IntroTutorialLinear`

Scan left to right until `arr[i] == V`.

### Optimal — `IntroTutorialBinarySearch`

`lo = 0, hi = n − 1`; while `lo ≤ hi`: check `mid`, then move `lo = mid + 1`
or `hi = mid − 1`.

## Complexity

| Approach      | Time     | Space |
| ------------- | -------- | ----- |
| Linear        | O(n)     | O(1)  |
| Binary search | O(log n) | O(1)  |

## What tripped me up

- **`lo ≤ hi`, not `lo < hi`,** in this "find exact value" form. With `<`, a
  one-element range is never checked.
- `mid = lo + (hi − lo) / 2` rather than `(lo + hi) / 2`, a habit that avoids
  overflow on huge index ranges.

## Run it

```bash
cd HackerRank/BinarySearch/IntroToTutorialChallenges
dotnet run
```
