# Taum and B'day

- **Link:** <https://www.hackerrank.com/challenges/taum-and-bday/problem>
- **Source:** HackerRank (Easy, 25 pts)
- **Pattern:** Math (greedy cost choice)

## The problem in my own words

Buy `b` black and `w` white gifts. They cost `bc` and `wc`, but any gift can be
converted to the other colour for `z`. What's the cheapest total?

## First-attempt notes

It's tempting to consider mixes ("buy some black directly, convert others"),
but every black gift faces the same two prices, so they should all be bought
the same, cheapest way.

## Key insight that unlocked it

Each colour's **effective unit price** is the cheaper of buying it directly or
buying the other colour and recolouring: `min(bc, wc + z)` for black,
`min(wc, bc + z)` for white. The two choices don't affect each other, so
minimising each gives the minimum total.

## Approach(es)

### Single approach — `TaumBday`

`b · min(bc, wc + z) + w · min(wc, bc + z)`. It's already O(1); there's nothing
to improve.

## Complexity

| Approach        | Time | Space |
| --------------- | ---- | ----- |
| Effective price | O(1) | O(1)  |

## What tripped me up

- **Overflow, twice.** `wc + z` can exceed `int`, and `b · price` can reach
  10⁹ · 10⁹ = 10¹⁸. Every quantity is a `long` (the max is about 9.2·10¹⁸).

## Run it

```bash
cd HackerRank/Math/TaumAndBday
dotnet run
```
