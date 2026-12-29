# WhatGetsIndexed · hidden folders, installed packages and version control are skipped

✅ **Holds.** Searching for "blueberry pancakes recipe" lists "kept-q7x4.txt" under ~/Kitchen/q7x4 as the only match ("1 result"), with the footer reading "Up to date". "hidden-q7x4.txt", "package-q7x4.txt" and "git-q7x4.txt", all saved earlier with the same recipe, are not listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: hidden folders, installed packages and version control are skipped
Given the same recipe saved in the home folder as "Kitchen/<id>/kept-<id>.txt", ".hidden-<id>/hidden-<id>.txt",
"node_modules/<id>/package-<id>.txt" and ".git/<id>/git-<id>.txt"
When the user searches for it, until "kept-<id>.txt" is listed
Then none of the other three is listed
```

**Test data**

- typed “.hidden-q7x4/hidden-q7x4.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “node_modules/q7x4/package-q7x4.txt” into “Path in the home folder, such as Docume…”
- typed “.git/q7x4/git-q7x4.txt” into “Path in the home folder, such as Docume…”
- typed “Kitchen/q7x4/kept-q7x4.txt” into “Path in the home folder, such as Docume…”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- ~/.hidden-q7x4/hidden-q7x4.txt saying "a recipe for blueberry pancakes"
- ~/node_modules/q7x4/package-q7x4.txt with the same recipe
- ~/.git/q7x4/git-q7x4.txt with the same recipe
- ~/Kitchen/q7x4/kept-q7x4.txt with the same recipe, saved last

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.hidden-q7x4/hidden-q7x4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.hidden-q7x4/hidden-q7x4.txt” into “Path in the home folder, such as Docume…”">

3. after: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “a recipe for blueberry pancakes” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “node_modules/q7x4/package-q7x4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “node_modules/q7x4/package-q7x4.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. after: type “.git/q7x4/git-q7x4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “.git/q7x4/git-q7x4.txt” into “Path in the home folder, such as Docume…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Kitchen/q7x4/kept-q7x4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Kitchen/q7x4/kept-q7x4.txt” into “Path in the home folder, such as Docume…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

**The screen it ended on**, after: type “blueberry pancakes recipe” into “Search files by meaning”

<img src="final.png" width="512" alt="hidden folders, installed packages and version control are skipped: the final screen">
