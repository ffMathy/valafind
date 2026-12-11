# WhatGetsIndexed · a folder removed in Settings leaves the results

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a folder removed in Settings leaves the results
Given a folder "Shelf-<id>" next to the home folder (outside it) holding "shelf-<id>.txt" about a lighthouse,
added in Settings as above and saved, and searching for the lighthouse lists "shelf-<id>.txt"
When the user removes both folders again and presses Save
Then "shelf-<id>.txt" is no longer listed
```

**Test data**

- typed “../Shelf-7q3k/shelf-7q3k.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the old lighthouse keeper and …” into “Contents”
- typed “ctrl+l” into “Keys to hold, such as ctrl+v”
- typed “~/../Shelf-7q3k/”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “old lighthouse keeper on the rocky coast” into “Search files by meaning”

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “../Shelf-7q3k/shelf-7q3k.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “../Shelf-7q3k/shelf-7q3k.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the old lighthouse keeper and …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the old lighthouse keeper and …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Index status and preferences”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Index status and preferences”">

6. after: click “Main menu”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Main menu”">

7. after: click “Add folder…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Add folder…”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “ctrl+l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+l” into “Keys to hold, such as ctrl+v”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: wait 1 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1 s">

12. after: press Enter<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Enter">

13. after: click “Select”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Select”">

14. after: click “Save”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Save”">

15. after: wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 1.5 s">

16. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: wait 1.5 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 1.5 s">

19. after: wait 2 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 2 s">

20. after: click “Index status and preferences”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Index status and preferences”">

21. after: wait 1 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 1 s">

22. after: click “Remove”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Remove”">

23. after: click “Remove”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Remove”">

24. after: wait 1.5 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 1.5 s">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a folder removed in Settings leaves the results: the final screen">
