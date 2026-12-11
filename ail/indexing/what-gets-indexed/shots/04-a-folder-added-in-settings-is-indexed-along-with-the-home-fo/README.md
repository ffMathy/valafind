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

- typed “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the old lighthouse at the harb…” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “~/../Shelf-k7q2/”
- typed “enter” into “Keys to hold, such as ctrl+v”
- typed “notes about the old lighthouse keeper a…” into “Search files by meaning”

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the old lighthouse at the harb…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the old lighthouse at the harb…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Main menu”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Main menu”">

6. after: click “Index status and preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Index status and preferences”">

7. after: click “Preferences”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Preferences”">

8. after: click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Index status and preferences”">

9. after: click “Index status and preferences”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Index status and preferences”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: click “Home”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Home”">

12. after: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: wait 1 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1 s">

15. after: press Enter on “~/../Shelf-k7q2/”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press Enter on “~/../Shelf-k7q2/”">

16. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “enter” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: click “Select”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Select”">

19. after: click “Save”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Save”">

20. after: wait 1.5 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 1.5 s">

21. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Tray icon”">

22. 👁 watched, 2.1 s after click “Tray icon”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Tray icon”">

23. 👁 watched, type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

24. 👁 watched, 1.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

25. 👁 watched, 2.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

26. 👁 watched, 3 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

27. 👁 watched, click “Index status and preferences”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, click “Index status and preferences”">

28. after: click “Tray icon”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tray icon”">

29. after: wait 1.5 s<br>
   <img src="step-29.png" width="512" alt="step 29: after: wait 1.5 s">

30. after: click “Remove”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Remove”">

**The screen it ended on**, after: click “Remove”

<img src="final.png" width="512" alt="a folder added in Settings is indexed along with the home folder: the final screen">
