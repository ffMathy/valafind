# WhatGetsIndexed · a folder added in Settings is indexed along with the home folder

❌ **Does not hold.** not decided after 30 actions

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

- typed “../Shelf-7k2q/shelf-7k2q.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the old lighthouse at the harb…” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “~/../Shelf-7k2q/”
- typed “enter” into “Keys to hold, such as ctrl+v”
- typed “old lighthouse keeper lighting the lamp” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “../Shelf-7k2q/shelf-7k2q.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “../Shelf-7k2q/shelf-7k2q.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the old lighthouse at the harb…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the old lighthouse at the harb…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Index status and preferences”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Index status and preferences”">

6. after: click “Main menu”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Main menu”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. after: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: click “home”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “home”">

11. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “enter” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Select”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Select”">

14. after: click “Save”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Save”">

15. after: click “Save”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Save”">

16. after: click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tray icon”">

17. after: wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 1.5 s">

18. after: type “old lighthouse keeper lighting the lamp” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “old lighthouse keeper lighting the lamp” into “Search files by meaning”">

19. after: wait 2 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 2 s">

20. after: click “Index status and preferences”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Index status and preferences”">

21. after: wait 1.5 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 1.5 s">

22. after: click “Remove”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Remove”">

23. after: click “Remove”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Remove”">

24. after: click “Save”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Save”">

25. after: click “Tray icon”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tray icon”">

**The screen it ended on**, after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

<img src="final.png" width="512" alt="a folder added in Settings is indexed along with the home folder: the final screen">
