# Sales by Match

- **Link:** <https://www.hackerrank.com/challenges/sock-merchant/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** HashMap (hash set)

## The problem in my own words

Given a pile of socks identified by colour number, count how many matching
pairs can be made.

## First-attempt notes

Sorting puts equal colours side by side, so pairs become neighbours. Walking
the sorted array and pairing equal adjacent socks works, but sorting is more
than the problem needs. I only ever ask "is there an unpaired sock of this
colour?"

## Key insight that unlocked it

Each colour is in one of two states: an unmatched sock is **waiting**, or not.
A hash set models exactly that. When a sock arrives, if its colour is waiting,
a pair is complete (remove it). Otherwise it starts waiting (add it). One pass,
no sorting.

## Approach(es)

### Basic — `SockMerchantSort`

Sort a copy; scan with `i`, and when `socks[i] == socks[i + 1]` count a pair
and skip both.

### Optimal — `SockMerchantHashSet`

`HashSet.Add` returns `false` when the colour is already present. In that case,
remove it and count a pair.

## Complexity

| Approach | Time       | Space |
| -------- | ---------- | ----- |
| Sort     | O(n log n) | O(n)  |
| HashSet  | O(n)       | O(c)  |

(`c` = number of distinct colours. A count-per-colour dictionary summing
`count / 2` works just as well.)

## What tripped me up

- In the sorted walk, a matched pair must **skip both** socks (`i++` inside the
  `if`), otherwise three socks of a colour would count as two pairs.

## Run it

```bash
cd HackerRank/HashMap/SalesByMatch
dotnet run
```
