# Super Reduced String

- **Link:** <https://www.hackerrank.com/challenges/reduced-string/problem>
- **Source:** HackerRank (Easy, 10 pts)
- **Pattern:** Stack (secondary: Strings)

## The problem in my own words

Keep deleting any two **adjacent equal** letters until no such pair is left.
Return what remains, or `Empty String` if everything cancelled.

## First-attempt notes

Do it literally: find a pair, remove it, rescan from the start. Deletions can
create new pairs (`baab → bb → ""`), which is why it restarts. Up to `n / 2`
passes of O(n) each.

## Key insight that unlocked it

This is bracket matching in disguise, so it's a job for a **stack**. Read
left to right and keep the letters that have survived so far on a stack. A new
letter either cancels the top (equal → pop) or is pushed. When a pair is
deleted, the letter that becomes adjacent to the next input is exactly the new
top, so cascades are handled in the same single pass. The final string doesn't
depend on deletion order, so this matches the rescan result.

## Approach(es)

### Basic — `SuperReducedStringRescan`

Loop: scan for the first `s[i] == s[i + 1]`, `Remove(i, 2)`, repeat until a full
scan finds nothing.

### Optimal — `SuperReducedStringStack`

A `StringBuilder` as the stack: pop (`Length--`) when the incoming letter
equals the last one, otherwise `Append`.

## Complexity

| Approach | Time  | Space |
| -------- | ----- | ----- |
| Rescan   | O(n²) | O(n)  |
| Stack    | O(n)  | O(n)  |

## What tripped me up

- The empty result must print exactly `Empty String`, not `""`.
- Using `StringBuilder` as the stack avoids reversing a `Stack<char>` at the end
  to rebuild the string in the right order.

## Run it

```bash
cd HackerRank/Stack/SuperReducedString
dotnet run
```
