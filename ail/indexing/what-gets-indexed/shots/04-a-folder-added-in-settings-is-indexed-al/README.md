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
```

**Test data**

- typed “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes from our visit to the old lightho…” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “~/../Shelf-k7q2/” into “.”

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “../Shelf-k7q2/shelf-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes from our visit to the old lightho…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes from our visit to the old lightho…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Index status and preferences”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Index status and preferences”">

6. after: click “Main menu”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Main menu”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. after: click “Home”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Home”">

9. after: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: click “Files”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Files”">

12. after: type “~/../Shelf-k7q2/” into “.”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “~/../Shelf-k7q2/” into “.”">

13. after: press Enter on “.”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press Enter on “.”">

14. after: type “~/../Shelf-k7q2/” into “.”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “~/../Shelf-k7q2/” into “.”">

15. after: press Enter on “.”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press Enter on “.”">

16. after: type “~/../Shelf-k7q2/” into “.”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “~/../Shelf-k7q2/” into “.”">

17. after: wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 1.5 s">

18. after: click “Files”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Files”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: wait 1 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 1 s">

21. after: type “~/../Shelf-k7q2/” into “.”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “~/../Shelf-k7q2/” into “.”">

22. after: press Enter on “.”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Enter on “.”">

23. after: type “~/../Shelf-k7q2/” into “.”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “~/../Shelf-k7q2/” into “.”">

24. after: press ~ on “.”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press ~ on “.”">

**The screen it ended on**, after: press / on “.”

<img src="final.png" width="512" alt="a folder added in Settings is indexed along with the home folder: the final screen">
