# WhatGetsIndexed · a folder added in Settings is indexed along with the home folder

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a folder added in Settings is indexed along with the home folder
Given a folder "Shelf-<id>" next to the home folder (outside it) holding "shelf-<id>.txt" about a lighthouse
When the user opens Settings, adds the home folder and "Shelf-<id>" with "Add folder…", and presses Save
Then searching for the lighthouse lists "shelf-<id>.txt"
When the user removes both folders again and presses Save
Then "shelf-<id>.txt" is no longer listed
```

**Test data**

- typed “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the old lighthouse keeper who …” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “/home/user/valafind/.ail/desktop/0/stat…”

**Steps** (20)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on the old lighthouse keeper who …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on the old lighthouse keeper who …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: click “Index status and preferences”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Index status and preferences”">

5. before: click “Index status and preferences”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Index status and preferences”">

6. before: wait 1.5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 1.5 s">

7. before: click “Home”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Home”">

8. before: click “Up Path”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Up Path”">

9. before: wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1.5 s">

10. before: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

11. before: click “Tap”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Tap”">

12. before: press Enter on “state”<br>
   <img src="step-12.png" width="320" alt="step 12: before: press Enter on “state”">

13. before: type “/home/user/valafind/.ail/desktop/0/stat…”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “/home/user/valafind/.ail/desktop/0/stat…”">

14. before: press Enter<br>
   <img src="step-14.png" width="320" alt="step 14: before: press Enter">

15. before: press Enter<br>
   <img src="step-15.png" width="320" alt="step 15: before: press Enter">

16. before: press End<br>
   <img src="step-16.png" width="320" alt="step 16: before: press End">

17. before: press Enter<br>
   <img src="step-17.png" width="320" alt="step 17: before: press Enter">

18. before: click “Home”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Home”">

19. before: press Enter<br>
   <img src="step-19.png" width="320" alt="step 19: before: press Enter">

20. before: click “Up Path”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Up Path”">

**The screen it ended on**

<img src="final.png" width="480" alt="a folder added in Settings is indexed along with the home folder: the final screen">
