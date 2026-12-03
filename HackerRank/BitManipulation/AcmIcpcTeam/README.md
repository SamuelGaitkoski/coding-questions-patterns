# ACM ICPC Team

- **Link:** <https://www.hackerrank.com/challenges/acm-icpc-team/problem>
- **Source:** HackerRank (Easy, 25 pts)
- **Pattern:** Bit Manipulation (bitsets + popcount)

## The problem in my own words

Each person's knowledge is a binary string over `m` topics. A two-person team
knows every topic that either member knows. Report the most topics any team
can know, and how many teams reach that maximum.

## First-attempt notes

Every pair, every character: `topic[a][j] == '1' || topic[b][j] == '1'`. With
`n, m ≤ 500` that's about 6·10⁷ character checks, which passes, but it handles
one topic at a time when the data is literally a string of bits.

## Key insight that unlocked it

Store each person as **bits** in an array of `ulong` words. Then a team's
knowledge is a **bitwise OR**, and counting known topics is a **population
count** (`BitOperations.PopCount`, a single CPU instruction on modern
hardware). Each operation covers 64 topics at once, so the pair loop gets
~64× less work. Packing is done once per person, not once per pair.

## Approach(es)

### Basic — `AcmTeamStrings`

For each pair, scan the two strings and count positions where either is `'1'`.

### Optimal — `AcmTeamBitsets`

Pack each string into `⌈m / 64⌉` words. For each pair, sum
`PopCount(a[w] | b[w])` over the words. Track the max and how many pairs hit it.

## Complexity

| Approach | Time                         | Space          |
| -------- | ---------------------------- | -------------- |
| Strings  | O(n² · m)                    | O(1)           |
| Bitsets  | O(n · m + n² · ⌈m / 64⌉)     | O(n · m / 64)  |

Same asymptotic shape in `n`; the win is the 64× factor in `m`, the classic
bitset speed-up.

## What tripped me up

- **`1UL << j`**, not `1 << j`. An `int` shift wraps at 32 bits and silently sets
  the wrong bit. The 70-topic test crosses a word boundary on purpose.
- When a new best is found, the team count **resets to 1**; it doesn't just
  increment.

## Run it

```bash
cd HackerRank/BitManipulation/AcmIcpcTeam
dotnet run
```
