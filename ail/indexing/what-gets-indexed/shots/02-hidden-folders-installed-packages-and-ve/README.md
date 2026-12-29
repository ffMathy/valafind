# WhatGetsIndexed · hidden folders, installed packages and version control are skipped

✅ **Holds.** Searching for "blueberry pancakes recipe" lists only "kept-q7k3.txt" under "~/Kitchen/q7k3". The header says "1 result" and the footer says "Up to date". "hidden-q7k3.txt", "package-q7k3.txt" and "git-q7k3.txt", saved earlier with the same text, are not listed.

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

- typed “.hidden-q7k3/hidden-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “node_modules/q7k3/package-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “.git/q7k3/git-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “Kitchen/q7k3/kept-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- ~/.hidden-q7k3/hidden-q7k3.txt saying "a recipe for blueberry pancakes"
- ~/node_modules/q7k3/package-q7k3.txt with the same text
- ~/.git/q7k3/git-q7k3.txt with the same text
- ~/Kitchen/q7k3/kept-q7k3.txt with the same text, saved last

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.hidden-q7k3/hidden-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.hidden-q7k3/hidden-q7k3.txt” into “Path in the home folder, such as Docume…”">

3. after: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “a recipe for blueberry pancakes” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “node_modules/q7k3/package-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “node_modules/q7k3/package-q7k3.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “.git/q7k3/git-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “.git/q7k3/git-q7k3.txt” into “Path in the home folder, such as Docume…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Kitchen/q7k3/kept-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Kitchen/q7k3/kept-q7k3.txt” into “Path in the home folder, such as Docume…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “blueberry pancakes recipe” into “Search files by meaning”">

**The screen it ended on**, after: wait 5 s

<img src="final.png" width="512" alt="hidden folders, installed packages and version control are skipped: the final screen">
