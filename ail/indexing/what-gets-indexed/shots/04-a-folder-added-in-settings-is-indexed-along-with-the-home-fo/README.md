# WhatGetsIndexed · a folder added in Settings is indexed along with the home folder

✅ **Holds.** First Then: after adding the home folder and Shelf-k7q2 in Settings and pressing Save, the footer read "Up to date" and searching "the old lighthouse keeper lighting the lamp" listed "shelf-k7q2.txt" (step 20). Second Then: after removing both folders and pressing Save, the reopened launcher's footer reads "Up to date" and the same search shows "0 results" and "No matching files". "shelf-k7q2.txt" is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a folder added in Settings is indexed along with the home folder
Given a folder "Shelf-<id>" next to the home folder (outside it) holding "shelf-<id>.txt" about a lighthouse
When the user opens Settings, adds "Shelf-<id>" with "Add folder…" (in the folder chooser: Home, then Ctrl+L, the
path "~/../Shelf-<id>/" and Enter), so the home folder and "Shelf-<id>" are listed, and presses Save
Then once the footer reads "Up to date", searching for the lighthouse lists "shelf-<id>.txt"
When the user removes both folders again and presses Save
Then "shelf-<id>.txt" is no longer listed
```

**Test data**

- typed “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the old lighthouse at the harb…” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “~/../Shelf-k7q2/”
- typed “the old lighthouse keeper lighting the …” into “Search files by meaning”
- a file Shelf-k7q2/shelf-k7q2.txt next to the home folder (~/../Shelf-k7q2/), about the old lighthouse keeper lighting the lamp
- Settings folders set to the home folder plus ~/../Shelf-k7q2, then both removed again

**Steps** (20)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on the old lighthouse at the harb…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on the old lighthouse at the harb…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: click “Index status and preferences”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Index status and preferences”">

5. before: click “Index status and preferences”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Index status and preferences”">

6. before: wait 1.5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 1.5 s">

7. before: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

8. before: click “Tap”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Tap”">

9. before: click “Files”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Files”">

10. before: type “~/../Shelf-k7q2/”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “~/../Shelf-k7q2/”">

11. before: press Enter<br>
   <img src="step-11.png" width="320" alt="step 11: before: press Enter">

12. before: click “Select”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Select”">

13. before: click “Save”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Save”">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

15. before: wait 2 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 2 s">

16. before: wait 1.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 1.5 s">

17. before: click “Remove”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Remove”">

18. before: click “Remove”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Remove”">

19. before: click “Save”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Save”">

20. before: wait 1.5 s<br>
   <img src="step-20.png" width="320" alt="step 20: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a folder added in Settings is indexed along with the home folder: the final screen">
