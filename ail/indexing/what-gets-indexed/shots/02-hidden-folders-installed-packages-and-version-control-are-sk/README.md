# WhatGetsIndexed · hidden folders, installed packages and version control are skipped

✅ **Holds.** Searching "blueberry pancakes recipe" lists "1 result": kept-k7q3.txt under ~/Kitchen/k7q3. hidden-k7q3.txt, package-k7q3.txt and git-k7q3.txt are not listed, and the footer reads "Up to date".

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

- typed “Kitchen/k7q3/kept-k7q3.txt” into “Path in the home folder, such as Docume…”
- typed “A recipe for blueberry pancakes: flour,…” into “Contents”
- typed “.hidden-k7q3/hidden-k7q3.txt” into “Path in the home folder, such as Docume…”
- typed “node_modules/k7q3/package-k7q3.txt” into “Path in the home folder, such as Docume…”
- typed “.git/k7q3/git-k7q3.txt” into “Path in the home folder, such as Docume…”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- the same blueberry pancake recipe saved as ~/Kitchen/k7q3/kept-k7q3.txt, ~/.hidden-k7q3/hidden-k7q3.txt, ~/node_modules/k7q3/package-k7q3.txt and ~/.git/k7q3/git-k7q3.txt

**Steps** (13)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Kitchen/k7q3/kept-k7q3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Kitchen/k7q3/kept-k7q3.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A recipe for blueberry pancakes: flour,…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A recipe for blueberry pancakes: flour,…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “.hidden-k7q3/hidden-k7q3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “.hidden-k7q3/hidden-k7q3.txt” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: wait 1.5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 1.5 s">

7. before: type “node_modules/k7q3/package-k7q3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “node_modules/k7q3/package-k7q3.txt” into “Path in the home folder, such as Docume…”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1.5 s">

10. before: type “.git/k7q3/git-k7q3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “.git/k7q3/git-k7q3.txt” into “Path in the home folder, such as Docume…”">

11. before: click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Run tool”">

12. before: wait 1.5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 1.5 s">

13. before: wait 3 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="hidden folders, installed packages and version control are skipped: the final screen">
