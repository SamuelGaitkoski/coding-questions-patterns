# Circular Array Rotation

- **Link:** <https://www.hackerrank.com/challenges/circular-array-rotation/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Math (modular indexing)

## The problem in my own words

Rotate an array right `k` times (each time the last element jumps to the
front), then answer a list of queries "what value is now at index `q`?".

## First-attempt notes

Rotating one step at a time is the literal reading. Two improvements come
quickly: `n` rotations bring the array back to where it started, so only
`k % n` matter, and the queries only need a few positions, not the whole
rotated array.

## Key insight that unlocked it

A right rotation by `k` moves the value at index `i` to `(i + k) mod n`.
Reading it backwards, the value now at `q` **came from `(q − k) mod n`**. So
each query is one array lookup, and nothing needs to move.

## Approach(es)

### Basic — `CircularArrayRotationSimulate`

Clone the array, do `k % n` single right-rotations with `Array.Copy`, then look
up each query.

### Optimal — `CircularArrayRotationIndex`

For each query, return `a[(q − k % n + n) % n]`.

## Complexity

| Approach | Time                  | Space |
| -------- | --------------------- | ----- |
| Simulate | O(n · min(k, n) + q)  | O(n)  |
| Index    | O(q)                  | O(1)  |

## What tripped me up

- **Negative modulo.** In C#, `(q − k) % n` is negative when `q < k`, so add `n`
  before the final `% n` (after reducing `k` to `k % n`).
- `Array.Copy` handles overlapping source/destination correctly. Shifting
  right one slot in place with it is safe.

## Run it

```bash
cd HackerRank/Math/CircularArrayRotation
dotnet run
```
