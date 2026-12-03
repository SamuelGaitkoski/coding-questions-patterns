# Save the Prisoner!

- **Link:** <https://www.hackerrank.com/challenges/save-the-prisoner/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Math (modular arithmetic)

## The problem in my own words

`n` prisoners sit in a circle numbered `1..n`. Starting at chair `s`, `m`
sweets are handed out one per chair, wrapping around. The last sweet is bad.
Which prisoner gets it?

## First-attempt notes

Hand out sweets one at a time, wrapping from `n` to `1`. It's clear, but `m` is
up to 10⁹ per test case.

## Key insight that unlocked it

The last sweet lands `m − 1` seats after `s`. Circular counting is modulo
arithmetic, **but only cleanly with 0-based ids**: convert `s` to `s − 1`, add
`m − 1`, take `% n`, and convert back with `+ 1`. That avoids the classic bug
where a 1-based `% n` produces a non-existent "prisoner 0".

## Approach(es)

### Brute force — `SaveThePrisonerSimulate`

Move the seat pointer `m − 1` times, wrapping `n → 1`.

### Optimal — `SaveThePrisonerModulo`

`((s − 1) + (m − 1)) % n + 1`, computed in `long`.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| Simulate | O(m) | O(1)  |
| Modulo   | O(1) | O(1)  |

## What tripped me up

- **Prisoner 0.** The tempting `(s + m − 1) % n` returns `0` when the answer is
  seat `n`. Shifting to 0-based first fixes that for free.
- **Overflow.** `s + m` can reach 2·10⁹, past `int.MaxValue`, so the sum is
  done in `long`.

## Run it

```bash
cd HackerRank/Math/SaveThePrisoner
dotnet run
```
