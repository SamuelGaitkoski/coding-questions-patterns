# Almost Sorted

- **Link:** <https://www.hackerrank.com/challenges/almost-sorted/problem>
- **Source:** HackerRank (Medium, 50 pts)
- **Pattern:** Sorting

## The problem in my own words

Given distinct integers, can **one** operation sort them ascending, either
swapping two elements or reversing one contiguous segment? Print `yes` plus the
operation (1-based indices), preferring `swap` when both work. Print just `yes`
if the array is already sorted, and `no` if neither operation works.

## First-attempt notes

Sorting a copy and diffing makes the problem concrete: everything outside the
first and last mismatched positions is already right, so those two positions
must be the swap ends or the reversal ends. Try both and compare to the sorted
copy. That's clean, and it's what most accepted solutions do, but the
O(n log n) sort only exists to *find* `l` and `r`.

## Key insight that unlocked it

The mismatched region can be found **without sorting**:

- `l` = the start of the **first descent** (`arr[i] > arr[i+1]`). Before it,
  the array is increasing and, since one operation must fix everything, already
  in place.
- `r` = the end of the **last descent**, scanning from the right.

If a single swap works, it must swap `l` and `r`. If a single reversal works,
it must reverse exactly `[l, r]`. Apply each in place, check sortedness in one
linear pass, and undo.

## Approach(es)

### Basic — `AlmostSortedCompareToSorted`

Sort a copy; find first/last mismatch `l`, `r`; try swap on a copy, then
reverse on a copy, comparing each to the sorted array.

### Optimal — `AlmostSortedDescents`

Find `l`/`r` from descents. Swap → `IsSorted` → undo. If that failed:
reverse → `IsSorted` → undo. The input array is left unchanged.

## Complexity

| Approach          | Time       | Extra space |
| ----------------- | ---------- | ----------- |
| Compare to sorted | O(n log n) | O(n)        |
| Descents          | O(n)       | O(1)        |

## What tripped me up

- **Swap wins ties.** `[4, 2]` and `[3, 2, 1]` can be fixed either way, so the
  swap check must come first.
- A reversal of length 2 is just a swap. Checking swap first covers that case
  for free.
- The optimal version mutates the array to test, so it **must undo** both
  operations. The harness checks that the input is unchanged after every call.

## Run it

```bash
cd HackerRank/Sorting/AlmostSorted
dotnet run
```
