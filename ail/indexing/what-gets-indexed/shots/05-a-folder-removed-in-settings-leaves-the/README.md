# WhatGetsIndexed · a folder removed in Settings leaves the results

✅ **Holds.** Before, searching for the lighthouse listed "shelf-q7m4.txt". I then removed both folders in Settings and pressed Save. Once the footer read "Up to date", the same search shows "0 results" and "No matching files", so "shelf-q7m4.txt" is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a folder removed in Settings leaves the results
Given a folder "Shelf-<id>" next to the home folder (outside it) holding "shelf-<id>.txt" about a lighthouse,
listed with the home folder in Valafind's settings (by the desktop tool "List folders in Valafind's settings",
not through Settings), and searching for the lighthouse lists "shelf-<id>.txt"
When the user opens Settings, removes both folders and presses Save
Then "shelf-<id>.txt" is no longer listed
```

**Test data**

- chose “Save a text file” in “Tool to run”
- typed “../Shelf-q7m4/shelf-q7m4.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the old lighthouse keeper who …” into “Contents”
- chose “List folders in Valafind's settings” in “Tool to run”
- typed “.
../Shelf-q7m4” into “Folders, one per line: paths in the hom…”
- typed “lighthouse keeper” into “Search files by meaning”
- typed “lighthouse keeper notes” into “Search files by meaning”
- a file ../Shelf-q7m4/shelf-q7m4.txt next to the home folder with notes about an old lighthouse keeper
- Valafind's settings set by the desktop tool to index ~ and ~/../Shelf-q7m4

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a text file” in “Tool to run”">

3. after: type “../Shelf-q7m4/shelf-q7m4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “../Shelf-q7m4/shelf-q7m4.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Notes on the old lighthouse keeper who …” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Notes on the old lighthouse keeper who …” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “List folders in Valafind's settings” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “List folders in Valafind's settings” in “Tool to run”">

7. after: type “.
../Shelf-q7m4” into “Folders, one per line: paths in the hom…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “.
../Shelf-q7m4” into “Folders, one per line: paths in the hom…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tray icon”">

11. after: click “Describe what you are looking for”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Describe what you are looking for”">

12. after: type “lighthouse keeper” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “lighthouse keeper” into “Search files by meaning”">

13. after: click “Main menu”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Main menu”">

14. after: click “Preferences”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Preferences”">

15. after: click “Remove”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Remove”">

16. after: click “Remove”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Remove”">

17. after: click “Save”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Save”">

18. after: click “Tray icon”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tray icon”">

**The screen it ended on**, after: type “lighthouse keeper notes” into “Search files by meaning”

<img src="final.png" width="512" alt="a folder removed in Settings leaves the results: the final screen">
