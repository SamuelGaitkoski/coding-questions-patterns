# Migratory Birds

- **Link:** <https://www.hackerrank.com/challenges/migratory-birds/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** HashMap (counting array)

## The problem in my own words

Each sighting is a bird-type id from 1 to 5. Return the id seen most often;
if several tie, return the smallest of them.

## First-attempt notes

Sorting groups equal ids into runs, and because smaller ids come first, the
first longest run found is automatically the right tie-break. It's neat, but it
pays O(n log n) to order data that only needs counting.

## Key insight that unlocked it

The keys are **five small integers**, so the "hash map" can be a plain array
indexed by id. One pass counts; a scan over ids `1..5` with a **strict** `>`
keeps the smallest id among ties. No hashing, no sorting.

## Approach(es)

### Basic — `MigratoryBirdsSort`

Sort a copy; track run lengths and replace the best only on a strictly longer
run.

### Optimal — `MigratoryBirdsCount`

`int[6]` counts; scan `id = 2..5`, replacing the best only when
`count[id] > count[best]`.

## Complexity

| Approach | Time       | Space |
| -------- | ---------- | ----- |
| Sort     | O(n log n) | O(n)  |
| Count    | O(n)       | O(1)  |

## What tripped me up

- **Tie-break direction.** Using `>=` in either version returns the *largest*
  id among ties. HackerRank's second sample (3 and 4 tie, answer 3) catches it.

## Run it

```bash
cd HackerRank/HashMap/MigratoryBirds
dotnet run
```
