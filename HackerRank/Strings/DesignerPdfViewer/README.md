# Designer PDF Viewer

- **Link:** <https://www.hackerrank.com/challenges/designer-pdf-viewer/problem>
- **Source:** HackerRank (Easy, 20 pts)
- **Pattern:** Strings (character → index lookup)

## The problem in my own words

Each lowercase letter has a height, and every letter is 1 mm wide. Selecting a
word highlights a rectangle as wide as the word and as tall as its tallest
letter. Return that rectangle's area.

## First-attempt notes

Width is just `word.Length`; the only work is finding the tallest letter.

## Key insight that unlocked it

`c − 'a'` turns a lowercase letter into its index `0..25`, so the height table
can be read directly. No dictionary from letter to height is needed. It's the
same trick as the 26-slot counting arrays in
[Happy Ladybugs](../../HashMap/HappyLadybugs/).

## Approach(es)

### Single approach — `DesignerPdfViewer`

Track the max of `h[c − 'a']` over the word, then multiply by the length. Every
letter must be looked at, so O(L) is optimal.

## Complexity

| Approach        | Time | Space |
| --------------- | ---- | ----- |
| Max over letters | O(L) | O(1)  |

## What tripped me up

- Nothing tricky. Multiplying by the number of *distinct* letters instead of
  the length would be wrong (`aaaa` is 4 mm wide, not 1).

## Run it

```bash
cd HackerRank/Strings/DesignerPdfViewer
dotnet run
```
