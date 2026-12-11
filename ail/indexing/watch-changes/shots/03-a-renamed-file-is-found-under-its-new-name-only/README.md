# WatchChanges · a renamed file is found under its new name only

✅ **Holds.** After renaming before-r7k2.txt to after-r7k2.txt (tool status: "done (moved to ~/Inbox/r7k2/after-r7k2.txt)"), searching "volcano eruption" shows "1 result": after-r7k2.txt in ~/Inbox/r7k2 with the volcano text. before-r7k2.txt is no longer listed. The status bar says "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a renamed file is found under its new name only
Given "Inbox/<id>/before-<id>.txt" about a volcano eruption is listed when searching for it
When the user renames it to "after-<id>.txt"
Then searching for "volcano eruption" lists "after-<id>.txt" and no longer "before-<id>.txt"
```

**Test data**

- typed “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the volcano eruption: lava flo…” into “Contents”
- typed “volcano eruption” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”
- typed “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”
- typed “volcano” into “Search files by meaning”
- a text file ~/Inbox/r7k2/before-r7k2.txt about a volcano eruption, renamed to ~/Inbox/r7k2/after-r7k2.txt

**Steps** (19)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on the volcano eruption: lava flo…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on the volcano eruption: lava flo…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “volcano eruption” into “Search files by meaning”">

5. before: wait 4 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 4 s">

6. before: choose “Rename a file” in “Tool to run”<br>
   <img src="step-06.png" width="320" alt="step 6: before: choose “Rename a file” in “Tool to run”">

7. before: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”">

8. before: type “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: wait 3 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 3 s">

11. before: type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “volcano eruption” into “Search files by meaning”">

12. before: wait 5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 5 s">

13. before: wait 6 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 6 s">

14. before: type “volcano” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “volcano” into “Search files by meaning”">

15. before: type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “volcano eruption” into “Search files by meaning”">

16. 👁 watched, 2 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 2 s after type “volcano eruption” into “Search files by meaning”">

17. 👁 watched, 4 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 4 s after type “volcano eruption” into “Search files by meaning”">

18. 👁 watched, 6 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 6 s after type “volcano eruption” into “Search files by meaning”">

19. 👁 watched, 8 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 8 s after type “volcano eruption” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a renamed file is found under its new name only: the final screen">
