# WhatGetsIndexed · a folder added in Settings is indexed along with the home folder

✅ **Holds.** After adding Shelf-k7r42 in Settings alongside the home folder and pressing Save, the footer reads "Up to date" and searching for "lighthouse guiding ships at night" lists "shelf-k7r42.txt" (1 result, 0.81) under .../state/Shelf-k7r42.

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

- typed “../Shelf-k7r42/shelf-k7r42.txt” into “Path in the home folder, such as Docume…”
- typed “The old lighthouse on the cliff guides …” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “~/../Shelf-k7r42/” into “Text field of dotnet”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “lighthouse guiding ships at night” into “Search files by meaning”
- a text file ~/../Shelf-k7r42/shelf-k7r42.txt, next to the home folder, saying "The old lighthouse on the cliff guides ships safely past the rocks at night with its bright rotating lamp."
- the folder Shelf-k7r42 added in Settings, listed along with the home folder

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “../Shelf-k7r42/shelf-k7r42.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “../Shelf-k7r42/shelf-k7r42.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The old lighthouse on the cliff guides …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The old lighthouse on the cliff guides …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Main menu”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Main menu”">

6. after: click “Preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Preferences”">

7. after: click “Add folder…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Add folder…”">

8. after: click “Home”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Home”">

9. after: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “~/../Shelf-k7r42/” into “Text field of dotnet”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “~/../Shelf-k7r42/” into “Text field of dotnet”">

12. after: press Enter on “Text field of dotnet”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Enter on “Text field of dotnet”">

13. after: press Enter on “Text field of dotnet”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press Enter on “Text field of dotnet”">

14. after: click “Save”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Save”">

15. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. 👁 watched, 1.1 s after type “lighthouse guiding ships at night” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after type “lighthouse guiding ships at night” into “Search files by meaning”">

18. 👁 watched, 2 s after type “lighthouse guiding ships at night” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after type “lighthouse guiding ships at night” into “Search files by meaning”">

19. 👁 watched, 3 s after type “lighthouse guiding ships at night” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3 s after type “lighthouse guiding ships at night” into “Search files by meaning”">

**The screen it ended on**, after: type “lighthouse guiding ships at night” into “Search files by meaning”

<img src="final.png" width="512" alt="a folder added in Settings is indexed along with the home folder: the final screen">
