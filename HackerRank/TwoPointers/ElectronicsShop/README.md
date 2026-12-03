# Electronics Shop

- **Link:** <https://www.hackerrank.com/challenges/electronics-shop/problem>
- **Source:** HackerRank (Easy, 15 pts)
- **Pattern:** Two Pointers (secondary: Sorting)

## The problem in my own words

Pick one keyboard and one USB drive. Spend as much as possible without going
over the budget `b`. Return what's spent, or `-1` if no pair is affordable.

## First-attempt notes

Every keyboard with every drive, keeping the best affordable total. It's
quadratic, but it's the reference I compare the faster version against.

## Key insight that unlocked it

"Best pair sum ≤ target" across two lists is the classic **two-pointer on
sorted data** setup (like Two Sum II, closest-sum variant). Sort keyboards
**ascending** and drives **descending**, then look at the current pair:

- **Over budget:** this drive is too expensive with this keyboard, and every
  later keyboard is pricier, so the drive is useless. Move to a cheaper drive.
- **Within budget:** record it. Any cheaper drive would only lower the total
  for this keyboard, so this keyboard is done. Move to a pricier keyboard.

Each step discards one item for good, so the walk is linear after sorting.

## Approach(es)

### Brute force — `GetMoneySpentBruteForce`

Double loop over keyboards × drives, keeping the max total `≤ b`.

### Optimal — `GetMoneySpentTwoPointers`

Sort as above; `i` on keyboards, `j` on drives; advance `j` when over budget,
otherwise record and advance `i`.

## Complexity

| Approach     | Time                     | Space    |
| ------------ | ------------------------ | -------- |
| Brute force  | O(n · m)                 | O(1)     |
| Two pointers | O(n log n + m log m)     | O(n + m) |

With HackerRank's limits (`n, m ≤ 1000`) both pass. The difference shows up as
the lists grow.

## What tripped me up

- The pointer rules only hold with **opposite** sort orders. Sorting both
  ascending makes the "discard" arguments false.
- `-1` must survive when nothing fits, so `best` starts at `-1` and is only
  replaced by affordable totals.

## Run it

```bash
cd HackerRank/TwoPointers/ElectronicsShop
dotnet run
```
