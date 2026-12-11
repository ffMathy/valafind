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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on the old lighthouse at the harb…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on the old lighthouse at the harb…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: click “Main menu”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Main menu”">

5. before: click “Index status and preferences”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Index status and preferences”">

6. before: click “Preferences”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Preferences”">

7. before: click “Index status and preferences”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Index status and preferences”">

8. before: click “Index status and preferences”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Index status and preferences”">

9. before: wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1.5 s">

10. before: click “Home”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Home”">

11. before: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

12. before: click “Tap”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Tap”">

13. before: wait 1 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 1 s">

14. before: press Enter on “~/../Shelf-k7q2/”<br>
   <img src="step-14.png" width="320" alt="step 14: before: press Enter on “~/../Shelf-k7q2/”">

15. before: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “enter” into “Keys to hold, such as ctrl+v”">

16. before: click “Tap”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Tap”">

17. before: click “Select”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Select”">

18. before: click “Save”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Save”">

19. before: wait 1.5 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1.5 s">

20. before: click “Tray icon”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Tray icon”">

21. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 1 s after click “Tray icon”">

22. 👁 watched, 2.1 s after click “Tray icon”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 2.1 s after click “Tray icon”">

23. 👁 watched, type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

24. 👁 watched, 1.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 1.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

25. 👁 watched, 2.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 2.1 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

26. 👁 watched, 3 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 3 s after type “notes about the old lighthouse keeper a…” into “Search files by meaning”">

27. 👁 watched, click “Index status and preferences”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, click “Index status and preferences”">

28. before: wait 1.5 s<br>
   <img src="step-28.png" width="320" alt="step 28: before: wait 1.5 s">

29. before: click “Remove”<br>
   <img src="step-29.png" width="320" alt="step 29: before: click “Remove”">

30. before: click “Remove”<br>
   <img src="step-30.png" width="320" alt="step 30: before: click “Remove”">

**The screen it ended on**

<img src="final.png" width="480" alt="a folder added in Settings is indexed along with the home folder: the final screen">
