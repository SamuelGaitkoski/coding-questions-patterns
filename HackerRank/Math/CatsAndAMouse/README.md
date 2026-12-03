# Cats and a Mouse

- **Link:** <https://www.hackerrank.com/challenges/cats-and-a-mouse/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Math (absolute distance)

## The problem in my own words

Two cats and a mouse sit on a line. Both cats run at the mouse at the same
speed, and the mouse stays put. Whoever arrives first gets it; if they arrive
together, they fight and the mouse escapes.

## First-attempt notes

No simulation is needed. The story about speed is there to say "speed doesn't
matter".

## Key insight that unlocked it

With equal speeds, **arrival time is proportional to distance**, so comparing
`|x − z|` with `|y − z|` decides it. The absolute value covers cats on either
side of the mouse.

## Approach(es)

### Single approach — `CatAndMouse`

Compute both distances; smaller wins; equal → `Mouse C`.

## Complexity

| Approach         | Time | Space |
| ---------------- | ---- | ----- |
| Compare distances | O(1) | O(1)  |

## What tripped me up

- Comparing raw differences (`x − z`) instead of absolute ones gets the wrong
  answer whenever the cats approach from opposite sides.

## Run it

```bash
cd HackerRank/Math/CatsAndAMouse
dotnet run
```
