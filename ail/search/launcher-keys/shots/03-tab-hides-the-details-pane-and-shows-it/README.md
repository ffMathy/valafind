# LauncherKeys · Tab hides the details pane and shows it again

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Tab hides the details pane and shows it again
Given results are shown with the details pane
When the user presses Tab
Then the pane is gone and the rows fill the width, their excerpts longer
When the user presses Tab again
Then the pane is back, showing the chosen result
```

**Test data**

- typed “notes” into “Search files by meaning”
- typed “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: we agreed on the travel …” into “Contents”
- typed “Documents/project-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Project notes: the launch plan, milesto…” into “Contents”
- typed “Documents/class-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Class notes: the lecture covered photos…” into “Contents”
- typed “meeting notes” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “tab” into “Keys to hold, such as ctrl+v”

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “notes” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “notes” into “Search files by meaning”">

3. after: wait 1.5 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1.5 s">

4. after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Meeting notes: we agreed on the travel …” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Meeting notes: we agreed on the travel …” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/project-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/project-notes.txt” into “Path in the home folder, such as Docume…”">

8. after: type “Project notes: the launch plan, milesto…” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Project notes: the launch plan, milesto…” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Documents/class-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Documents/class-notes.txt” into “Path in the home folder, such as Docume…”">

11. after: type “Class notes: the lecture covered photos…” into “Contents”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Class notes: the lecture covered photos…” into “Contents”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 4 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 4 s">

14. after: wait 5 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 5 s">

15. after: wait 10 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 10 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. after: type “meeting notes” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “meeting notes” into “Search files by meaning”">

18. after: wait 20 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 20 s">

19. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-19.png" width="512" alt="step 19: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: wait 3 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 3 s">

22. after: wait 2 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 2 s">

23. after: type “notes” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “notes” into “Search files by meaning”">

24. after: wait 2 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 2 s">

25. after: press Tab on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press Tab on “Search files by meaning”">

26. after: wait 1 s<br>
   <img src="step-26.png" width="512" alt="step 26: after: wait 1 s">

27. 👁 watched, 0.6 s after press Tab on “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.6 s after press Tab on “Search files by meaning”">

28. 👁 watched, 1.1 s after press Tab on “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.1 s after press Tab on “Search files by meaning”">

29. 👁 watched, 1.6 s after press Tab on “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.6 s after press Tab on “Search files by meaning”">

30. 👁 watched, type “tab” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, type “tab” into “Keys to hold, such as ctrl+v”">

31. after: press Tab on “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: after: press Tab on “Search files by meaning”">

32. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.5 s after click “Tap”">

33. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Tap”">

34. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.5 s after click “Tap”">

35. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Tab hides the details pane and shows it again: the final screen">
