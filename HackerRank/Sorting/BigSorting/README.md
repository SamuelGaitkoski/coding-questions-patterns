# Big Sorting

- **Link:** <https://www.hackerrank.com/challenges/big-sorting/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Sorting (custom comparator)

## The problem in my own words

Sort a list of positive integers given as strings. Each can have up to 10⁶
digits, and there are no leading zeros.

## First-attempt notes

The numbers are far too big for `long`, so `BigInteger.Parse` and a numeric
sort is the obvious fix. It's correct, but parsing a million-digit number is
expensive, and every comparison then works on big numbers, when the strings
already hold everything needed to compare them.

## Key insight that unlocked it

Without leading zeros, **more digits means a bigger number**. Only numbers of
the same length need a closer look, and for those, comparing character by
character from the left is exactly numeric comparison (`'0' < '1' < … < '9'`
in ordinal order). So the comparator is: length first, then
`string.CompareOrdinal`. No parsing at all.

## Approach(es)

### Basic — `BigSortingParse`

`OrderBy(BigInteger.Parse)`.

### Optimal — `BigSortingByLength`

`Array.Sort` with `(a, b) => lengths differ ? compare lengths : CompareOrdinal`.

## Complexity

`D` = total digits, `d` = length of the strings being compared.

| Approach  | Time                                          | Extra space |
| --------- | --------------------------------------------- | ----------- |
| Parse     | parse all `D` digits + O(n log n) big compares | O(D)        |
| By length | O(n log n) compares, O(d) only on length ties | O(n)        |

## What tripped me up

- **Plain string sorting is wrong.** Lexicographically `"10" < "9"`. Length has to
  be compared first.
- **Culture-aware comparison.** `string.Compare` without `Ordinal` uses
  culture rules. For digit strings use `CompareOrdinal`, which is also faster.

## Run it

```bash
cd HackerRank/Sorting/BigSorting
dotnet run
```
