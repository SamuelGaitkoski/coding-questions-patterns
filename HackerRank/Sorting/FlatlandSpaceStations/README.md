# Flatland Space Stations

- **Link:** <https://www.hackerrank.com/challenges/flatland-space-stations/problem>
- **Source:** HackerRank (Easy, 25 pts)
- **Pattern:** Sorting (gaps between sorted points)

## The problem in my own words

Cities `0..n−1` sit 1 km apart on a line, and some cities have a space
station. For each city, find the distance to the nearest station. Return the
largest of those distances.

## First-attempt notes

Checking every station from every city is direct and correct. With `n` up to
10⁵ and up to `n` stations, though, that's up to 10¹⁰ steps, and almost all of
them compare a city with a station nowhere near it.

## Key insight that unlocked it

Once the stations are **sorted**, the cities fall into regions, and the
farthest city in each region is easy to locate:

- before the first station: city `0`, at distance `c[0]`;
- after the last station: city `n − 1`, at distance `n − 1 − c[last]`;
- between two neighbouring stations: the **midpoint** of the gap, at distance
  `⌊gap / 2⌋`.

So the answer only depends on the stations, not on how many cities there are.

## Approach(es)

### Brute force — `FlatlandSpaceStationsBruteForce`

For each city, take the min distance to all stations; return the max.

### Optimal — `FlatlandSpaceStationsGaps`

Sort a copy of the stations, start with the two edge distances, then take the
max with `(c[i] − c[i − 1]) / 2` for each neighbouring pair.

## Complexity

| Approach    | Time       | Space |
| ----------- | ---------- | ----- |
| Brute force | O(n · m)   | O(1)  |
| Gaps        | O(m log m) | O(m)  |

## What tripped me up

- **The input isn't sorted.** HackerRank's stations can come in any order,
  hence the sort.
- The edges aren't gaps. A city before the first station has only one station
  to walk to, so its distance is the **full** stretch, not half.

## Run it

```bash
cd HackerRank/Sorting/FlatlandSpaceStations
dotnet run
```
