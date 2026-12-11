# WhatGetsIndexed · a folder removed in Settings leaves the results

✅ **Holds.** Before the change, the search for the lighthouse listed "shelf-k7q2.txt". I then opened Settings, removed both folders (home and Shelf-k7q2) and pressed Save. The footer now reads "Up to date", and the same search shows "0 results" and "No matching files". "shelf-k7q2.txt" is no longer listed.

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

- typed “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the old lighthouse at the harb…” into “Contents”
- chose “List folders in Valafind's settings” in “Tool to run”
- typed “.
../Shelf-k7q2” into “Folders, one per line: paths in the hom…”
- typed “notes about the old lighthouse at the h…” into “Search files by meaning”
- a file "../Shelf-k7q2/shelf-k7q2.txt" next to the home folder, with notes about the old lighthouse at the harbour
- Valafind's folders set to the home folder and "../Shelf-k7q2" with the desktop tool "List folders in Valafind's settings"

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the old lighthouse at the harb…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the old lighthouse at the harb…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “List folders in Valafind's settings” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “List folders in Valafind's settings” in “Tool to run”">

6. after: type “.
../Shelf-k7q2” into “Folders, one per line: paths in the hom…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “.
../Shelf-k7q2” into “Folders, one per line: paths in the hom…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: type “notes about the old lighthouse at the h…” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “notes about the old lighthouse at the h…” into “Search files by meaning”">

11. after: click “Main menu”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Main menu”">

12. after: click “Preferences”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Preferences”">

13. after: click “Remove”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Remove”">

14. after: click “Remove”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Remove”">

15. after: click “Save”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Save”">

16. after: click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tray icon”">

**The screen it ended on**, after: type “notes about the old lighthouse at the h…” into “Search files by meaning”

<img src="final.png" width="512" alt="a folder removed in Settings leaves the results: the final screen">
