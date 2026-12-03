# Bigger is Greater

- **Link:** <https://www.hackerrank.com/challenges/bigger-is-greater/problem>
- **Source:** HackerRank (Medium, 35 pts)
- **Pattern:** Two Pointers (secondary: Strings)

## The problem in my own words

Rearrange the letters of a word into the **smallest** word that is still
**strictly greater** than the original (lexicographically). If the word is
already the largest arrangement of its letters, return `no answer`. In other
words: the *next permutation*.

## First-attempt notes

Generating all permutations and sorting is out (words go up to 100 letters).
Thinking about it like an odometer helped: to get the very next value, change
the **rightmost** position that can still go up, and make everything after it
as small as possible.

## Key insight that unlocked it

Scan from the right. As long as letters are non-increasing (`dcba`), that
suffix is already at its maximum, and no rearrangement of it alone can grow.
The first letter that breaks the run, the **pivot** `s[i] < s[i+1]`, is the
one to bump:

1. Swap the pivot with the **smallest letter to its right that is bigger** than
   it. Because the suffix is descending, that's the **rightmost** such letter.
2. Make the suffix as small as possible (ascending). After the swap the suffix
   is *still descending*, so instead of sorting it, just **reverse** it with two
   pointers.

## Approach(es)

### Basic — `BiggerIsGreaterSuffixSort`

For each `i` from the right, scan the suffix for the smallest letter greater
than `s[i]`. On the first hit, swap and `Array.Sort` the suffix. Correct
without knowing the descending-suffix property, but it pays for a scan per
position and a sort.

### Optimal — `BiggerIsGreaterNextPermutation`

Find the pivot with one leftward scan, find the successor with one leftward
scan, swap, then reverse the suffix with two pointers. Three linear passes.

## Complexity

| Approach         | Time        | Space |
| ---------------- | ----------- | ----- |
| Suffix + sort    | O(n²)       | O(n)  |
| Next permutation | O(n)        | O(n)  |

(The O(n) space is the mutable `char[]` copy of the immutable string.)

## What tripped me up

- **Duplicates.** The comparisons must be `>=` when finding the pivot and `<=`
  when finding the successor. With `>`/`<`, `dcbb` or `bb` would be "bumped" by
  swapping equal letters, producing the same word instead of `no answer`.
- Reversing, not sorting, the suffix. It's only valid *because* the suffix is
  descending both before and after the swap.

## Run it

```bash
cd HackerRank/TwoPointers/BiggerIsGreater
dotnet run
```
