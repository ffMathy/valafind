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
- typed “Notes on the old lighthouse on the rock…” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “~/../Shelf-k7q2/” into “.”
- typed “asciitilde” into “Keys to hold, such as ctrl+v”
- typed “slash” into “Keys to hold, such as ctrl+v”
- typed “period” into “Keys to hold, such as ctrl+v”
- typed “BackSpace” into “Keys to hold, such as ctrl+v”

**Steps** (26)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on the old lighthouse on the rock…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on the old lighthouse on the rock…” into “Contents”">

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

8. before: wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1.5 s">

9. before: wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1.5 s">

10. before: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

11. before: click “Tap”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Tap”">

12. before: click “home”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “home”">

13. before: type “~/../Shelf-k7q2/” into “.”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “~/../Shelf-k7q2/” into “.”">

14. before: click “.”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “.”">

15. before: press ~ on “.”<br>
   <img src="step-15.png" width="320" alt="step 15: before: press ~ on “.”">

16. before: type “asciitilde” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “asciitilde” into “Keys to hold, such as ctrl+v”">

17. before: click “Tap”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Tap”">

18. before: type “slash” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “slash” into “Keys to hold, such as ctrl+v”">

19. before: click “Tap”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Tap”">

20. before: type “period” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “period” into “Keys to hold, such as ctrl+v”">

21. before: click “Tap”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Tap”">

22. before: click “Tap”<br>
   <img src="step-22.png" width="320" alt="step 22: before: click “Tap”">

23. before: click “Tap”<br>
   <img src="step-23.png" width="320" alt="step 23: before: click “Tap”">

24. before: type “slash” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="320" alt="step 24: before: type “slash” into “Keys to hold, such as ctrl+v”">

25. before: type “BackSpace” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="320" alt="step 25: before: type “BackSpace” into “Keys to hold, such as ctrl+v”">

26. before: click “Tap”<br>
   <img src="step-26.png" width="320" alt="step 26: before: click “Tap”">

**The screen it ended on**

<img src="final.png" width="480" alt="a folder added in Settings is indexed along with the home folder: the final screen">
