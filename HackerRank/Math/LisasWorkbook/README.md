# Lisa's Workbook

- **Link:** <https://www.hackerrank.com/challenges/lisa-workbook/problem>
- **Source:** HackerRank (Easy, 25 pts)
- **Pattern:** Math (interval check)

## The problem in my own words

A workbook has chapters with `arr[i]` problems each, numbered from 1 within the
chapter. A page fits up to `k` problems, and each chapter starts on a fresh
page. Pages are numbered from 1 through the whole book. Count the problems
whose number equals the number of the page they're printed on.

## First-attempt notes

Lay the book out problem by problem: bump the page counter whenever a problem
is the first on its page, and compare problem number with page number. It's
correct and simple, but it visits every problem when the question is really
about pages.

## Key insight that unlocked it

A page holds a **contiguous range** of problem numbers `[first, last]`, with
`last = min(first + k − 1, arr[i])`. Since a page number is a single value, the
page has at most one special problem, and it has one exactly when
`first ≤ page ≤ last`. So one interval check per page replaces `k` comparisons.

## Approach(es)

### Basic — `WorkbookPerProblem`

For each chapter and problem, start a new page when `(problem − 1) % k == 0`,
then count `problem == page`.

### Optimal — `WorkbookPerPage`

For each chapter, step `first = 1, 1 + k, …`, increment the page and count it
if `page ∈ [first, last]`.

## Complexity

| Approach    | Time               | Space |
| ----------- | ------------------ | ----- |
| Per problem | O(Σ arr[i])        | O(1)  |
| Per page    | O(Σ ⌈arr[i] / k⌉)  | O(1)  |

## What tripped me up

- **New chapter, new page,** even if the last page of the previous chapter had
  room. The per-chapter loop restarts `first` at 1, which handles it.
- The last page of a chapter may be partly empty, so `last` has to be capped at
  `arr[i]`.

## Run it

```bash
cd HackerRank/Math/LisasWorkbook
dotnet run
```
