# Append and Delete

- **Link:** <https://www.hackerrank.com/challenges/append-and-delete/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Strings (common prefix + parity)

## The problem in my own words

Transform `s` into `t` using **exactly** `k` operations. Each operation either
appends a letter or deletes the last letter. Deleting from an empty string is
allowed and leaves it empty. Is it possible?

## First-attempt notes

The minimum is easy: delete back to the common prefix, then append the rest of
`t`. The trouble is the word **exactly**. Spare operations have to be used up
somehow, and the samples (`aba → aba` in 7) show that's subtle. I first wrote
the "try every amount to keep" version to reason about it, and backed it with
an exhaustive search in the test harness to be sure.

## Key insight that unlocked it

There are two ways to burn surplus operations:

1. **Append + delete pairs.** Each pair wastes exactly 2, so the surplus must be
   **even**.
2. **Deleting from an empty string** wastes 1 at a time. That's only available
   after deleting **everything**, which costs `|s| + |t|` operations in total
   (wipe, then type `t`).

Keeping less than the full common prefix costs 2 extra per character, the same
parity as the minimum plan, so it never helps, except the extreme "keep
nothing" plan that unlocks rule 2. So:

- `k ≥ |s| + |t|` → **Yes**
- `k ≥ min` and `(k − min)` even → **Yes**
- otherwise → **No**

## Approach(es)

### Basic — `AppendAndDeleteTryKeeps`

For every `keep` from `0` to the common-prefix length, compute the operation
count and accept if the surplus is even, or if `keep == 0` (free empty
deletions).

### Optimal — `AppendAndDeleteFormula`

The two-rule closed form above.

## Complexity

| Approach  | Time               | Space |
| --------- | ------------------ | ----- |
| Try keeps | O(\|s\| + \|t\|)   | O(1)  |
| Formula   | O(common prefix)   | O(1)  |

The harness also checks both against a brute-force search over **all**
operation sequences on short random strings.

## What tripped me up

- **`k` too large is not automatically "No".** `aba → aba` with `k = 7` works:
  delete 3, one no-op delete, then append 3.
- **`k` too large is not automatically "Yes" either.** `abc → abd` with `k = 3`
  fails: minimum 2, surplus 1 is odd, and wiping needs 6.

## Run it

```bash
cd HackerRank/Strings/AppendAndDelete
dotnet run
```
