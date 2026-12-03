# Jumping on the Clouds

- **Link:** <https://www.hackerrank.com/challenges/jumping-on-the-clouds/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Dynamic Programming (secondary: Greedy)

## The problem in my own words

Clouds are either safe (`0`) or thunderclouds (`1`). From cloud 0, I jump
forward 1 or 2 clouds at a time, never landing on a thundercloud. What's the
fewest jumps to reach the last cloud? A path always exists.

## First-attempt notes

"Fewest steps with choices of 1 or 2" is the climbing-stairs shape, so DP is
the safe first move: the best way to reach cloud `i` comes from the best way to
reach `i − 1` or `i − 2`. It's correct with no cleverness required, and it's
the oracle I check the greedy version against.

## Key insight that unlocked it

Both jumps cost the same (one jump), and a 2-jump gets further, so **taking the
2-jump whenever it lands safely is never worse**. Because a path is guaranteed,
two thunderclouds are never adjacent, so jumping ahead never strands me. The DP
table collapses to a single pointer.

## Approach(es)

### Basic — `JumpingOnCloudsDp`

`jumps[0] = 0`; for each safe `i`, `jumps[i] = 1 + min(jumps[i − 1], jumps[i − 2])`
over reachable predecessors.

### Optimal — `JumpingOnCloudsGreedy`

From `i`, jump to `i + 2` if it exists and is safe, otherwise to `i + 1`; count
jumps until the last cloud.

## Complexity

| Approach | Time | Space |
| -------- | ---- | ----- |
| DP       | O(n) | O(n)  |
| Greedy   | O(n) | O(1)  |

## What tripped me up

- **Greedy needs a reason.** Here it's the equal cost per jump plus the
  guaranteed path. If jumps had different costs, the greedy choice wouldn't be
  safe, but the DP would still work.
- Near the end, `i + 2` may run past the last cloud. The bounds check makes the
  final hop a 1-jump.

## Run it

```bash
cd HackerRank/DynamicProgramming/JumpingOnTheClouds
dotnet run
```
