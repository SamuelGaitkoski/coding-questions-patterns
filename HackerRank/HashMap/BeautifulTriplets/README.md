# Beautiful Triplets

- **Link:** <https://www.hackerrank.com/challenges/beautiful-triplets/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** HashMap (counting lookups)

## The problem in my own words

The array is sorted ascending. Count index triples `i < j < k` whose values
form an arithmetic progression with step `d`:
`arr[j] − arr[i] = arr[k] − arr[j] = d`.

## First-attempt notes

Three nested loops test every triple. It's direct but cubic, and it ignores
that once the first value is fixed, the other two values are completely
determined.

## Key insight that unlocked it

A beautiful triplet starting at value `v` **must** be `(v, v + d, v + 2d)`. So
there's nothing to search, just "do those values exist, and how many times?".
Because the array is sorted and `d > 0`, larger values always sit at larger
indices, so the `i < j < k` condition takes care of itself. With repeated
values the number of triplets for this `v` is `count[v + d] · count[v + 2d]`.

## Approach(es)

### Brute force — `BeautifulTripletsBruteForce`

All `i < j < k`, check both differences.

### Optimal — `BeautifulTripletsCounts`

Build `value → count`, then sum `count[v + d] · count[v + 2d]` over every
element `v` (each occurrence of `v` is its own starting index).

## Complexity

| Approach    | Time  | Space |
| ----------- | ----- | ----- |
| Brute force | O(n³) | O(1)  |
| Counts      | O(n)  | O(n)  |

## What tripped me up

- **Duplicates.** A plain `HashSet` ("does `v + d` exist?") counts one triplet
  where `[1, 6, 7, 7, …]` has two. Counting occurrences fixes it. HackerRank's
  sample 1 contains exactly this case.
- The index ordering is only free because the array is sorted. On unsorted
  input, `v + d` could appear before `v`.

## Run it

```bash
cd HackerRank/HashMap/BeautifulTriplets
dotnet run
```
