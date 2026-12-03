# Happy Ladybugs

- **Link:** <https://www.hackerrank.com/challenges/happy-ladybugs/problem>
- **Source:** HackerRank (Easy, 30 pts)
- **Pattern:** HashMap (counting array)

## The problem in my own words

A board holds ladybugs (letters = colours) and empty cells (`_`). A ladybug is
happy when at least one neighbour has its colour. I can move any ladybug into
any empty cell as often as I like. Can every ladybug be made happy?

## First-attempt notes

It looks like a search over moves, but the "move anywhere" rule is very
generous. It took a couple of samples to see that the actual layout barely
matters once there's a free cell.

## Key insight that unlocked it

Split on whether there's an empty cell:

- **No `_`:** nothing can move, so the answer is whether the board is
  *already* happy (every bug matches a neighbour).
- **At least one `_`:** a spare cell lets me rearrange bugs freely, so I can
  group each colour together. That fails only if some colour has **exactly
  one** ladybug, since a lone bug has nobody to stand next to.

So beyond the already-happy check, it's purely a **counting** question.

## Approach(es)

### Basic — `HappyLadybugsRescan`

With a free cell, for each bug count its colour with a full scan
(`b.Count(...)`) and fail on a count of 1.

### Optimal — `HappyLadybugsCount`

One pass fills `int[26]` and notes whether `_` appears, then checks for any
count equal to 1.

## Complexity

| Approach | Time  | Space |
| -------- | ----- | ----- |
| Rescan   | O(n²) | O(1)  |
| Count    | O(n)  | O(1)  |

## What tripped me up

- **No empty cell is a different problem.** `AABCBC` has no singletons yet is
  `NO`, because nothing can move. `AABBC` fails for both reasons.
- A board of only `_` (or a single `_`) has no ladybugs, so the answer is
  vacuously `YES`.

## Run it

```bash
cd HackerRank/HashMap/HappyLadybugs
dotnet run
```
