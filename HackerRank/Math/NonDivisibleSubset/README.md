# Non-Divisible Subset

- **Link:** <https://www.hackerrank.com/challenges/non-divisible-subset/problem>
- **Source:** HackerRank (Medium, 20 pts)
- **Pattern:** Math (modular arithmetic; secondary: counting / Greedy)

## The problem in my own words

Given numbers `s` and a divisor `k`, pick as many numbers as possible such that
**no two** of the chosen numbers add up to a multiple of `k`. Return how many
can be picked.

## First-attempt notes

"Largest subset with a pairwise condition" sounds like an exponential search,
and the brute force really is: try all 2ⁿ subsets and test every pair. With
`n` up to 10⁵ that's hopeless. I couldn't see a greedy rule over the actual
values until I stopped looking at the values.

## Key insight that unlocked it

`(a + b) % k == 0` depends only on `a % k` and `b % k`: two numbers clash
exactly when their remainders are `r` and `k − r`. So I can throw away the
numbers and keep a **count per remainder**. Then the choices are independent:

- For each complementary pair of buckets `(r, k − r)` I can take one whole
  bucket but not both. Take the **larger**.
- Remainder `0` clashes with itself (`0 + 0 ≡ 0`), so at most **one** multiple
  of `k`.
- If `k` is even, remainder `k/2` also clashes with itself, so again at most
  **one**.

## Approach(es)

### Brute force — `NonDivisibleSubsetBruteForce`

Enumerate every bitmask, skip any that can't beat the current best, and check
all pairs in the subset. It's only useful as an oracle for small inputs.

### Optimal — `NonDivisibleSubsetRemainders`

Count remainders into an array of size `k`, then sum
`min(count[0], 1)` plus, for `r = 1 .. k/2`, either `max(count[r], count[k−r])`
or `min(count[r], 1)` when `r == k − r`.

## Complexity

| Approach    | Time        | Space |
| ----------- | ----------- | ----- |
| Brute force | O(2ⁿ · n²)  | O(1)  |
| Remainders  | O(n + k)    | O(k)  |

## What tripped me up

- Forgetting the **self-pairing buckets**. Both `0` and `k/2` (for even `k`)
  must be capped at one element, or the answer is too big.
- Looping `r` up to `k/2` *inclusive*, or the `k/2` bucket is never counted.
- In a namespace called `...Math...`, plain `Math.Max` resolves to the
  namespace, not `System.Math`, hence the fully qualified calls.

## Run it

```bash
cd HackerRank/Math/NonDivisibleSubset
dotnet run
```
