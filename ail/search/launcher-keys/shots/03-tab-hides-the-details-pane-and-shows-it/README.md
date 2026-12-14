# LauncherKeys · Tab hides the details pane and shows it again

✅ **Holds.** After the first Tab the details pane was gone, the rows filled the width and their excerpts showed in full (the screen saved before the second Tab). After the second Tab the details pane is back, showing "meeting-notes.txt", the chosen and highlighted first row, and the row excerpts are cut short again with "the r…".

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
- typed “Meeting notes from the Monday planning …” into “Contents”
- typed “Documents/lecture-notes.txt” into “Path in the home folder, such as Docume…”
- typed “meeting notes” into “Search files by meaning”
- chose “Install the model while Valafind runs” in “Tool to run”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- ~/Documents/meeting-notes.txt and ~/Documents/lecture-notes.txt, each containing "Meeting notes from the Monday planning session: we agreed on the travel budget, the release dates and who takes the notes next week."
- the model installed and Valafind restarted so the files were indexed

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Meeting notes from the Monday planning …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Meeting notes from the Monday planning …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/lecture-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lecture-notes.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 10 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 10 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: type “meeting notes” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “meeting notes” into “Search files by meaning”">

11. after: wait 15 s, not the 30 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s, not the 30 s asked for: a wait is at most 15 s, so a longer one takes several">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: choose “Install the model while Valafind runs” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Install the model while Valafind runs” in “Tool to run”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: wait 8 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 8 s">

19. after: click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tray icon”">

20. after: type “meeting notes” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “meeting notes” into “Search files by meaning”">

21. after: wait 5 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 5 s">

22. after: press Tab on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Tab on “Search files by meaning”">

**The screen it ended on**, after: press Tab on “Search files by meaning”

<img src="final.png" width="512" alt="Tab hides the details pane and shows it again: the final screen">
