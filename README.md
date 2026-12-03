# Coding Questions Patterns 🧩

A personal practice repository for mastering data structures and algorithms in **C#**, organized **by pattern** rather than by problem number. Solutions come from multiple platforms (**LeetCode**, **Coderbyte**, **HackerRank**), each kept in its own top-level folder so the sources never mix.

> Looking for problems by difficulty instead of by pattern? See [`LEVELS.md`](LEVELS.md).

## Why organize by pattern?

Most LeetCode problems are variations on a small set of recurring techniques. Once you recognize the *pattern* behind a problem, the solution often follows naturally. Grouping solutions this way trains pattern-recognition — the single most useful skill for interviews and real engineering work — instead of memorizing one-off answers.

## How it's organized

Each pattern lives in its own folder. Inside, every problem gets its own subfolder containing:

- **`<Problem>.cs`** — the solution(s), with educational inline comments. When a problem has more than one instructive approach (e.g. brute force vs. optimal), each is a separate method.
- **`README.md`** — a write-up filled out from [`TEMPLATE.md`](TEMPLATE.md): the approach, key insight, complexity, and what tripped me up.
- **`Program.cs`** — a small runnable test harness so each solution can be verified independently.

The top level splits by **source**; inside each source, problems are grouped **by pattern**, and every problem is a self-contained subfolder (its own .NET project):

```
coding-questions-patterns/
├── README.md            ← you are here (pattern index)
├── LEVELS.md            ← the same problems indexed by difficulty
├── TEMPLATE.md          ← copy this for every new problem
├── LeetCode/
│   ├── HashMap/
│   │   ├── TwoSum/
│   │   │   ├── TwoSum.csproj
│   │   │   ├── TwoSum.cs
│   │   │   ├── Program.cs
│   │   │   └── README.md
│   │   └── RomanToInteger/
│   ├── Math/
│   │   └── PalindromeNumber/
│   └── Strings/
│       └── LongestCommonPrefix/
├── Coderbyte/
│   ├── Strings/
│   ├── Math/
│   └── ...               ← same pattern folders, mirrored per source
└── HackerRank/
    ├── BinarySearch/
    ├── BitManipulation/
    ├── DynamicProgramming/
    ├── Greedy/
    ├── HashMap/
    ├── Math/
    ├── Matrix/
    ├── RangeQuery/
    ├── Simulation/
    ├── SlidingWindow/
    ├── Sorting/
    ├── Stack/
    ├── Strings/
    └── TwoPointers/
```

## Patterns

| Pattern        | Idea in one line                                                        |
| -------------- | ---------------------------------------------------------------------- |
| HashMap        | Trade space for time — remember what you've seen for O(1) lookups.      |
| Two Pointers   | Walk two indices toward each other (or in tandem) over sorted data.     |
| Sliding Window | Maintain a moving range and update it incrementally instead of redoing work. |
| Binary Search  | Halve the search space each step on monotonic / sorted data.           |
| Linked List    | Pointer manipulation — fast/slow pointers, reversal, dummy heads.       |
| Math           | Digit/number manipulation — modulo, integer division, overflow care.   |
| Strings        | Character-level scanning — compare positions across strings, prefixes/suffixes. |
| Stack          | Last-in-first-out matching — brackets, spans, nearest-smaller/greater.  |
| Tree           | Binary-tree traversal and structure — preorder, symmetry, construction. |
| Matrix         | 2-D grid scanning — sliding blocks, row/column walks, determinants.     |
| Sorting        | Order the data first, then a single linear pass solves it.             |
| Dynamic Programming | Build answers from overlapping subproblems (or a combinatorial shortcut). |
| Greedy         | Make the locally forced/best choice and prove it never needs undoing.   |
| Bit Manipulation | Pack booleans into machine words — OR/AND/popcount 64 at a time.      |
| Simulation     | Model the process exactly as described — state carried step by step.   |
| Range Query    | Precompute so range questions (min, sum) answer without rescanning.     |

## Progress

| Problem | Source | Pattern | Difficulty | Solution |
| ------- | ------ | ------- | ---------- | -------- |
| [1. Two Sum](https://leetcode.com/problems/two-sum/) | LeetCode | HashMap | Easy | [LeetCode/HashMap/TwoSum/](LeetCode/HashMap/TwoSum/) |
| [9. Palindrome Number](https://leetcode.com/problems/palindrome-number/) | LeetCode | Math | Easy | [LeetCode/Math/PalindromeNumber/](LeetCode/Math/PalindromeNumber/) |
| [13. Roman to Integer](https://leetcode.com/problems/roman-to-integer/) | LeetCode | HashMap | Easy | [LeetCode/HashMap/RomanToInteger/](LeetCode/HashMap/RomanToInteger/) |
| [14. Longest Common Prefix](https://leetcode.com/problems/longest-common-prefix/) | LeetCode | Strings | Easy | [LeetCode/Strings/LongestCommonPrefix/](LeetCode/Strings/LongestCommonPrefix/) |
| Alphabet Soup | Coderbyte | Strings | Easy | [Coderbyte/Strings/AlphabetSoup/](Coderbyte/Strings/AlphabetSoup/) |
| ArithGeo | Coderbyte | Math | Easy | [Coderbyte/Math/ArithGeo/](Coderbyte/Math/ArithGeo/) |
| Check Numbers | Coderbyte | Math | Easy | [Coderbyte/Math/CheckNumbers/](Coderbyte/Math/CheckNumbers/) |
| Fibonacci Checker | Coderbyte | Math | Easy | [Coderbyte/Math/FibonacciChecker/](Coderbyte/Math/FibonacciChecker/) |
| Find Intersection | Coderbyte | Two Pointers | Easy | [Coderbyte/TwoPointers/FindIntersection/](Coderbyte/TwoPointers/FindIntersection/) |
| First Factorial | Coderbyte | Math | Easy | [Coderbyte/Math/FirstFactorial/](Coderbyte/Math/FirstFactorial/) |
| First Reverse | Coderbyte | Strings | Easy | [Coderbyte/Strings/FirstReverse/](Coderbyte/Strings/FirstReverse/) |
| Letter Capitalize | Coderbyte | Strings | Easy | [Coderbyte/Strings/LetterCapitalize/](Coderbyte/Strings/LetterCapitalize/) |
| Letter Changes | Coderbyte | Strings | Easy | [Coderbyte/Strings/LetterChanges/](Coderbyte/Strings/LetterChanges/) |
| Longest Word | Coderbyte | Strings | Easy | [Coderbyte/Strings/LongestWord/](Coderbyte/Strings/LongestWord/) |
| Moving Median | Coderbyte | Sliding Window | Easy | [Coderbyte/SlidingWindow/MovingMedian/](Coderbyte/SlidingWindow/MovingMedian/) |
| Other Products | Coderbyte | Math | Easy | [Coderbyte/Math/OtherProducts/](Coderbyte/Math/OtherProducts/) |
| Palindrome | Coderbyte | Strings | Easy | [Coderbyte/Strings/Palindrome/](Coderbyte/Strings/Palindrome/) |
| Power of 2 | Coderbyte | Math | Easy | [Coderbyte/Math/PowerOfTwo/](Coderbyte/Math/PowerOfTwo/) |
| Product Digits | Coderbyte | Math | Easy | [Coderbyte/Math/ProductDigits/](Coderbyte/Math/ProductDigits/) |
| Question Marks | Coderbyte | Strings | Easy | [Coderbyte/Strings/QuestionMarks/](Coderbyte/Strings/QuestionMarks/) |
| Remove Brackets | Coderbyte | Stack | Easy | [Coderbyte/Stack/RemoveBrackets/](Coderbyte/Stack/RemoveBrackets/) |
| Simple Adding | Coderbyte | Math | Easy | [Coderbyte/Math/SimpleAdding/](Coderbyte/Math/SimpleAdding/) |
| Simple Symbols | Coderbyte | Strings | Easy | [Coderbyte/Strings/SimpleSymbols/](Coderbyte/Strings/SimpleSymbols/) |
| String Periods | Coderbyte | Strings | Easy | [Coderbyte/Strings/StringPeriods/](Coderbyte/Strings/StringPeriods/) |
| Time Convert | Coderbyte | Math | Easy | [Coderbyte/Math/TimeConvert/](Coderbyte/Math/TimeConvert/) |
| Username Validation | Coderbyte | Strings | Easy | [Coderbyte/Strings/UsernameValidation/](Coderbyte/Strings/UsernameValidation/) |
| Vowel Square | Coderbyte | Matrix | Easy | [Coderbyte/Matrix/VowelSquare/](Coderbyte/Matrix/VowelSquare/) |
| Consecutive | Coderbyte | Sorting | Medium | [Coderbyte/Sorting/Consecutive/](Coderbyte/Sorting/Consecutive/) |
| K Unique Characters | Coderbyte | Sliding Window | Medium | [Coderbyte/SlidingWindow/KUniqueCharacters/](Coderbyte/SlidingWindow/KUniqueCharacters/) |
| Minimum Window Substring | Coderbyte | Sliding Window | Medium | [Coderbyte/SlidingWindow/MinimumWindowSubstring/](Coderbyte/SlidingWindow/MinimumWindowSubstring/) |
| Number Encoding | Coderbyte | Strings | Medium | [Coderbyte/Strings/NumberEncoding/](Coderbyte/Strings/NumberEncoding/) |
| Preorder Traversal | Coderbyte | Tree | Medium | [Coderbyte/Tree/PreorderTraversal/](Coderbyte/Tree/PreorderTraversal/) |
| Prime Mover | Coderbyte | Math | Medium | [Coderbyte/Math/PrimeMover/](Coderbyte/Math/PrimeMover/) |
| Run Length | Coderbyte | Strings | Medium | [Coderbyte/Strings/RunLength/](Coderbyte/Strings/RunLength/) |
| String Reduction | Coderbyte | Strings | Medium | [Coderbyte/Strings/StringReduction/](Coderbyte/Strings/StringReduction/) |
| Symmetric Tree | Coderbyte | Tree | Medium | [Coderbyte/Tree/SymmetricTree/](Coderbyte/Tree/SymmetricTree/) |
| Tree Constructor | Coderbyte | Tree | Medium | [Coderbyte/Tree/TreeConstructor/](Coderbyte/Tree/TreeConstructor/) |
| Chessboard Traveling | Coderbyte | Dynamic Programming | Hard | [Coderbyte/DynamicProgramming/ChessboardTraveling/](Coderbyte/DynamicProgramming/ChessboardTraveling/) |
| Kaprekar's Constant | Coderbyte | Math | Hard | [Coderbyte/Math/KaprekarsConstant/](Coderbyte/Math/KaprekarsConstant/) |
| Matrix Determinant | Coderbyte | Matrix | Hard | [Coderbyte/Matrix/MatrixDeterminant/](Coderbyte/Matrix/MatrixDeterminant/) |
| [3D Surface Area](https://www.hackerrank.com/challenges/3d-surface-area/problem) | HackerRank | Matrix | Medium | [HackerRank/Matrix/ThreeDSurfaceArea/](HackerRank/Matrix/ThreeDSurfaceArea/) |
| [Absolute Permutation](https://www.hackerrank.com/challenges/absolute-permutation/problem) | HackerRank | Math | Medium | [HackerRank/Math/AbsolutePermutation/](HackerRank/Math/AbsolutePermutation/) |
| [Almost Sorted](https://www.hackerrank.com/challenges/almost-sorted/problem) | HackerRank | Sorting | Medium | [HackerRank/Sorting/AlmostSorted/](HackerRank/Sorting/AlmostSorted/) |
| [Bigger is Greater](https://www.hackerrank.com/challenges/bigger-is-greater/problem) | HackerRank | Two Pointers | Medium | [HackerRank/TwoPointers/BiggerIsGreater/](HackerRank/TwoPointers/BiggerIsGreater/) |
| [Beautiful Triplets](https://www.hackerrank.com/challenges/beautiful-triplets/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/BeautifulTriplets/](HackerRank/HashMap/BeautifulTriplets/) |
| [Between Two Sets](https://www.hackerrank.com/challenges/between-two-sets/problem) | HackerRank | Math | Easy | [HackerRank/Math/BetweenTwoSets/](HackerRank/Math/BetweenTwoSets/) |
| [Chocolate Feast](https://www.hackerrank.com/challenges/chocolate-feast/problem) | HackerRank | Math | Easy | [HackerRank/Math/ChocolateFeast/](HackerRank/Math/ChocolateFeast/) |
| [Circular Array Rotation](https://www.hackerrank.com/challenges/circular-array-rotation/problem) | HackerRank | Math | Easy | [HackerRank/Math/CircularArrayRotation/](HackerRank/Math/CircularArrayRotation/) |
| [Cut the Sticks](https://www.hackerrank.com/challenges/cut-the-sticks/problem) | HackerRank | Sorting | Easy | [HackerRank/Sorting/CutTheSticks/](HackerRank/Sorting/CutTheSticks/) |
| [Divisible Sum Pairs](https://www.hackerrank.com/challenges/divisible-sum-pairs/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/DivisibleSumPairs/](HackerRank/HashMap/DivisibleSumPairs/) |
| [Electronics Shop](https://www.hackerrank.com/challenges/electronics-shop/problem) | HackerRank | Two Pointers | Easy | [HackerRank/TwoPointers/ElectronicsShop/](HackerRank/TwoPointers/ElectronicsShop/) |
| [Halloween Sale](https://www.hackerrank.com/challenges/halloween-sale/problem) | HackerRank | Math | Easy | [HackerRank/Math/HalloweenSale/](HackerRank/Math/HalloweenSale/) |
| [Manasa and Stones](https://www.hackerrank.com/challenges/manasa-and-stones/problem) | HackerRank | Math | Easy | [HackerRank/Math/ManasaAndStones/](HackerRank/Math/ManasaAndStones/) |
| [Minimum Distances](https://www.hackerrank.com/challenges/minimum-distances/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/MinimumDistances/](HackerRank/HashMap/MinimumDistances/) |
| [Picking Numbers](https://www.hackerrank.com/challenges/picking-numbers/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/PickingNumbers/](HackerRank/HashMap/PickingNumbers/) |
| [Repeated String](https://www.hackerrank.com/challenges/repeated-string/problem) | HackerRank | Math | Easy | [HackerRank/Math/RepeatedString/](HackerRank/Math/RepeatedString/) |
| [Sales by Match](https://www.hackerrank.com/challenges/sock-merchant/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/SalesByMatch/](HackerRank/HashMap/SalesByMatch/) |
| [Save the Prisoner!](https://www.hackerrank.com/challenges/save-the-prisoner/problem) | HackerRank | Math | Easy | [HackerRank/Math/SaveThePrisoner/](HackerRank/Math/SaveThePrisoner/) |
| [Sequence Equation](https://www.hackerrank.com/challenges/permutation-equation/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/SequenceEquation/](HackerRank/HashMap/SequenceEquation/) |
| [Sherlock and Squares](https://www.hackerrank.com/challenges/sherlock-and-squares/problem) | HackerRank | Math | Easy | [HackerRank/Math/SherlockAndSquares/](HackerRank/Math/SherlockAndSquares/) |
| [Strange Counter](https://www.hackerrank.com/challenges/strange-code/problem) | HackerRank | Math | Easy | [HackerRank/Math/StrangeCounter/](HackerRank/Math/StrangeCounter/) |
| [Subarray Division](https://www.hackerrank.com/challenges/the-birthday-bar/problem) | HackerRank | Sliding Window | Easy | [HackerRank/SlidingWindow/SubarrayDivision/](HackerRank/SlidingWindow/SubarrayDivision/) |
| [Super Reduced String](https://www.hackerrank.com/challenges/reduced-string/problem) | HackerRank | Stack | Easy | [HackerRank/Stack/SuperReducedString/](HackerRank/Stack/SuperReducedString/) |
| [Utopian Tree](https://www.hackerrank.com/challenges/utopian-tree/problem) | HackerRank | Math | Easy | [HackerRank/Math/UtopianTree/](HackerRank/Math/UtopianTree/) |
| [ACM ICPC Team](https://www.hackerrank.com/challenges/acm-icpc-team/problem) | HackerRank | Bit Manipulation | Easy | [HackerRank/BitManipulation/AcmIcpcTeam/](HackerRank/BitManipulation/AcmIcpcTeam/) |
| [Append and Delete](https://www.hackerrank.com/challenges/append-and-delete/problem) | HackerRank | Strings | Easy | [HackerRank/Strings/AppendAndDelete/](HackerRank/Strings/AppendAndDelete/) |
| [Beautiful Days at the Movies](https://www.hackerrank.com/challenges/beautiful-days-at-the-movies/problem) | HackerRank | Math | Easy | [HackerRank/Math/BeautifulDaysAtTheMovies/](HackerRank/Math/BeautifulDaysAtTheMovies/) |
| [Big Sorting](https://www.hackerrank.com/challenges/big-sorting/problem) | HackerRank | Sorting | Easy | [HackerRank/Sorting/BigSorting/](HackerRank/Sorting/BigSorting/) |
| [Birthday Cake Candles](https://www.hackerrank.com/challenges/birthday-cake-candles/problem) | HackerRank | Sorting | Easy | [HackerRank/Sorting/BirthdayCakeCandles/](HackerRank/Sorting/BirthdayCakeCandles/) |
| [Day of the Programmer](https://www.hackerrank.com/challenges/day-of-the-programmer/problem) | HackerRank | Math | Easy | [HackerRank/Math/DayOfTheProgrammer/](HackerRank/Math/DayOfTheProgrammer/) |
| [Diagonal Difference](https://www.hackerrank.com/challenges/diagonal-difference/problem) | HackerRank | Matrix | Easy | [HackerRank/Matrix/DiagonalDifference/](HackerRank/Matrix/DiagonalDifference/) |
| [Drawing Book](https://www.hackerrank.com/challenges/drawing-book/problem) | HackerRank | Math | Easy | [HackerRank/Math/DrawingBook/](HackerRank/Math/DrawingBook/) |
| [Equalize the Array](https://www.hackerrank.com/challenges/equality-in-a-array/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/EqualizeTheArray/](HackerRank/HashMap/EqualizeTheArray/) |
| [Fair Rations](https://www.hackerrank.com/challenges/fair-rations/problem) | HackerRank | Greedy | Easy | [HackerRank/Greedy/FairRations/](HackerRank/Greedy/FairRations/) |
| [Flatland Space Stations](https://www.hackerrank.com/challenges/flatland-space-stations/problem) | HackerRank | Sorting | Easy | [HackerRank/Sorting/FlatlandSpaceStations/](HackerRank/Sorting/FlatlandSpaceStations/) |
| [Happy Ladybugs](https://www.hackerrank.com/challenges/happy-ladybugs/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/HappyLadybugs/](HackerRank/HashMap/HappyLadybugs/) |
| [Intro to Tutorial Challenges](https://www.hackerrank.com/challenges/tutorial-intro/problem) | HackerRank | Binary Search | Easy | [HackerRank/BinarySearch/IntroToTutorialChallenges/](HackerRank/BinarySearch/IntroToTutorialChallenges/) |
| [Jumping on the Clouds](https://www.hackerrank.com/challenges/jumping-on-the-clouds/problem) | HackerRank | Dynamic Programming | Easy | [HackerRank/DynamicProgramming/JumpingOnTheClouds/](HackerRank/DynamicProgramming/JumpingOnTheClouds/) |
| [Lisa's Workbook](https://www.hackerrank.com/challenges/lisa-workbook/problem) | HackerRank | Math | Easy | [HackerRank/Math/LisasWorkbook/](HackerRank/Math/LisasWorkbook/) |
| [Migratory Birds](https://www.hackerrank.com/challenges/migratory-birds/problem) | HackerRank | HashMap | Easy | [HackerRank/HashMap/MigratoryBirds/](HackerRank/HashMap/MigratoryBirds/) |
| [Mini-Max Sum](https://www.hackerrank.com/challenges/mini-max-sum/problem) | HackerRank | Math | Easy | [HackerRank/Math/MiniMaxSum/](HackerRank/Math/MiniMaxSum/) |
| [Modified Kaprekar Numbers](https://www.hackerrank.com/challenges/kaprekar-numbers/problem) | HackerRank | Math | Easy | [HackerRank/Math/ModifiedKaprekarNumbers/](HackerRank/Math/ModifiedKaprekarNumbers/) |
| [Number Line Jumps](https://www.hackerrank.com/challenges/kangaroo/problem) | HackerRank | Math | Easy | [HackerRank/Math/NumberLineJumps/](HackerRank/Math/NumberLineJumps/) |
| [Service Lane](https://www.hackerrank.com/challenges/service-lane/problem) | HackerRank | Range Query | Easy | [HackerRank/RangeQuery/ServiceLane/](HackerRank/RangeQuery/ServiceLane/) |
| [A Very Big Sum](https://www.hackerrank.com/challenges/a-very-big-sum/problem) | HackerRank | Math | Easy | [HackerRank/Math/AVeryBigSum/](HackerRank/Math/AVeryBigSum/) |
| [Angry Professor](https://www.hackerrank.com/challenges/angry-professor/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/AngryProfessor/](HackerRank/Simulation/AngryProfessor/) |
| [Apple and Orange](https://www.hackerrank.com/challenges/apple-and-orange/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/AppleAndOrange/](HackerRank/Simulation/AppleAndOrange/) |
| [Bill Division](https://www.hackerrank.com/challenges/bon-appetit/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/BillDivision/](HackerRank/Simulation/BillDivision/) |
| [Breaking the Records](https://www.hackerrank.com/challenges/breaking-best-and-worst-records/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/BreakingTheRecords/](HackerRank/Simulation/BreakingTheRecords/) |
| [Cats and a Mouse](https://www.hackerrank.com/challenges/cats-and-a-mouse/problem) | HackerRank | Math | Easy | [HackerRank/Math/CatsAndAMouse/](HackerRank/Math/CatsAndAMouse/) |
| [Cavity Map](https://www.hackerrank.com/challenges/cavity-map/problem) | HackerRank | Matrix | Easy | [HackerRank/Matrix/CavityMap/](HackerRank/Matrix/CavityMap/) |
| [Compare the Triplets](https://www.hackerrank.com/challenges/compare-the-triplets/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/CompareTheTriplets/](HackerRank/Simulation/CompareTheTriplets/) |
| [Counting Valleys](https://www.hackerrank.com/challenges/counting-valleys/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/CountingValleys/](HackerRank/Simulation/CountingValleys/) |
| [Designer PDF Viewer](https://www.hackerrank.com/challenges/designer-pdf-viewer/problem) | HackerRank | Strings | Easy | [HackerRank/Strings/DesignerPdfViewer/](HackerRank/Strings/DesignerPdfViewer/) |
| [Find Digits](https://www.hackerrank.com/challenges/find-digits/problem) | HackerRank | Math | Easy | [HackerRank/Math/FindDigits/](HackerRank/Math/FindDigits/) |
| [Grading Students](https://www.hackerrank.com/challenges/grading/problem) | HackerRank | Math | Easy | [HackerRank/Math/GradingStudents/](HackerRank/Math/GradingStudents/) |
| [Jumping on the Clouds: Revisited](https://www.hackerrank.com/challenges/jumping-on-the-clouds-revisited/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/JumpingOnTheCloudsRevisited/](HackerRank/Simulation/JumpingOnTheCloudsRevisited/) |
| [Library Fine](https://www.hackerrank.com/challenges/library-fine/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/LibraryFine/](HackerRank/Simulation/LibraryFine/) |
| [Plus Minus](https://www.hackerrank.com/challenges/plus-minus/problem) | HackerRank | Math | Easy | [HackerRank/Math/PlusMinus/](HackerRank/Math/PlusMinus/) |
| [Simple Array Sum](https://www.hackerrank.com/challenges/simple-array-sum/problem) | HackerRank | Math | Easy | [HackerRank/Math/SimpleArraySum/](HackerRank/Math/SimpleArraySum/) |
| [Solve Me First](https://www.hackerrank.com/challenges/solve-me-first/problem) | HackerRank | Math | Easy | [HackerRank/Math/SolveMeFirst/](HackerRank/Math/SolveMeFirst/) |
| [Staircase](https://www.hackerrank.com/challenges/staircase/problem) | HackerRank | Strings | Easy | [HackerRank/Strings/Staircase/](HackerRank/Strings/Staircase/) |
| [Taum and B'day](https://www.hackerrank.com/challenges/taum-and-bday/problem) | HackerRank | Math | Easy | [HackerRank/Math/TaumAndBday/](HackerRank/Math/TaumAndBday/) |
| [The Hurdle Race](https://www.hackerrank.com/challenges/the-hurdle-race/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/TheHurdleRace/](HackerRank/Simulation/TheHurdleRace/) |
| [Time Conversion](https://www.hackerrank.com/challenges/time-conversion/problem) | HackerRank | Strings | Easy | [HackerRank/Strings/TimeConversion/](HackerRank/Strings/TimeConversion/) |
| [Viral Advertising](https://www.hackerrank.com/challenges/strange-advertising/problem) | HackerRank | Simulation | Easy | [HackerRank/Simulation/ViralAdvertising/](HackerRank/Simulation/ViralAdvertising/) |
| [Climbing the Leaderboard](https://www.hackerrank.com/challenges/climbing-the-leaderboard/problem) | HackerRank | Binary Search | Medium | [HackerRank/BinarySearch/ClimbingTheLeaderboard/](HackerRank/BinarySearch/ClimbingTheLeaderboard/) |
| [Encryption](https://www.hackerrank.com/challenges/encryption/problem) | HackerRank | Strings | Medium | [HackerRank/Strings/Encryption/](HackerRank/Strings/Encryption/) |
| [Extra Long Factorials](https://www.hackerrank.com/challenges/extra-long-factorials/problem) | HackerRank | Math | Medium | [HackerRank/Math/ExtraLongFactorials/](HackerRank/Math/ExtraLongFactorials/) |
| [Forming a Magic Square](https://www.hackerrank.com/challenges/magic-square-forming/problem) | HackerRank | Matrix | Medium | [HackerRank/Matrix/FormingAMagicSquare/](HackerRank/Matrix/FormingAMagicSquare/) |
| [Larry's Array](https://www.hackerrank.com/challenges/larrys-array/problem) | HackerRank | Math | Medium | [HackerRank/Math/LarrysArray/](HackerRank/Math/LarrysArray/) |
| [Non-Divisible Subset](https://www.hackerrank.com/challenges/non-divisible-subset/problem) | HackerRank | Math | Medium | [HackerRank/Math/NonDivisibleSubset/](HackerRank/Math/NonDivisibleSubset/) |
| [Organizing Containers of Balls](https://www.hackerrank.com/challenges/organizing-containers-of-balls/problem) | HackerRank | Sorting | Medium | [HackerRank/Sorting/OrganizingContainersOfBalls/](HackerRank/Sorting/OrganizingContainersOfBalls/) |
| [Queen's Attack II](https://www.hackerrank.com/challenges/queens-attack-2/problem) | HackerRank | Matrix | Medium | [HackerRank/Matrix/QueensAttackII/](HackerRank/Matrix/QueensAttackII/) |
| [The Bomberman Game](https://www.hackerrank.com/challenges/bomber-man/problem) | HackerRank | Matrix | Medium | [HackerRank/Matrix/TheBombermanGame/](HackerRank/Matrix/TheBombermanGame/) |
| [The Grid Search](https://www.hackerrank.com/challenges/the-grid-search/problem) | HackerRank | Matrix | Medium | [HackerRank/Matrix/TheGridSearch/](HackerRank/Matrix/TheGridSearch/) |
| [The Time in Words](https://www.hackerrank.com/challenges/the-time-in-words/problem) | HackerRank | Strings | Medium | [HackerRank/Strings/TheTimeInWords/](HackerRank/Strings/TheTimeInWords/) |
| [Matrix Layer Rotation](https://www.hackerrank.com/challenges/matrix-rotation-algo/problem) | HackerRank | Matrix | Hard | [HackerRank/Matrix/MatrixLayerRotation/](HackerRank/Matrix/MatrixLayerRotation/) |

## Running a solution

Each problem folder is a self-contained .NET console project:

```bash
cd LeetCode/HashMap/TwoSum
dotnet run
```

> Requires the [.NET SDK](https://dotnet.microsoft.com/download).
