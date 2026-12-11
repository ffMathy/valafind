# WhatGetsIndexed · hidden folders, installed packages and version control are skipped

✅ **Holds.** Searching "blueberry pancakes recipe" lists "1 result": kept-q7k3.txt under ~/Kitchen/q7k3. hidden-q7k3.txt, package-q7k3.txt and git-q7k3.txt are not listed, with the footer reading "Up to date".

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

- typed “Kitchen/q7k3/kept-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “.hidden-q7k3/hidden-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “node_modules/q7k3/package-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “.git/q7k3/git-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- ~/Kitchen/q7k3/kept-q7k3.txt saying "a recipe for blueberry pancakes"
- ~/.hidden-q7k3/hidden-q7k3.txt with the same text
- ~/node_modules/q7k3/package-q7k3.txt with the same text
- ~/.git/q7k3/git-q7k3.txt with the same text

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Kitchen/q7k3/kept-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Kitchen/q7k3/kept-q7k3.txt” into “Path in the home folder, such as Docume…”">

2. before: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “a recipe for blueberry pancakes” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “.hidden-q7k3/hidden-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “.hidden-q7k3/hidden-q7k3.txt” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “node_modules/q7k3/package-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “node_modules/q7k3/package-q7k3.txt” into “Path in the home folder, such as Docume…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: type “.git/q7k3/git-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “.git/q7k3/git-q7k3.txt” into “Path in the home folder, such as Docume…”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: wait 1.5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1.5 s">

12. before: wait 2 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="hidden folders, installed packages and version control are skipped: the final screen">
