# NarrowResults · the time menu keeps only recent files

✅ **Holds.** With "Past week" picked, the menu's button read "Past week" and the heading said 1 result: only new-notes.txt was listed, not old-notes.txt. After picking "Any time" the button reads "Any time" and the heading says "2 results · 2 ms". "old-notes.txt" is listed again with "~/Documents · 3 Mar 2020", alongside new-notes.txt.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the time menu keeps only recent files
Given a note "old-notes.txt" last changed on 3 March 2020 and a note "new-notes.txt" changed today, both about plums
When the user searches for "plums" and picks "Past week" from the "Any time" menu
Then the menu's button reads "Past week", and "new-notes.txt" is listed but "old-notes.txt" is not
When the user picks "Any time"
Then "old-notes.txt" is listed again, dated "3 Mar 2020"
```

**Test data**

- typed “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about plums: the plum tree in the…” into “Contents”
- typed “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/old-notes.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “plums” into “Search files by meaning”
- ~/Documents/old-notes.txt, a note about plums, its date set to 2020-03-03 10:00
- ~/Documents/new-notes.txt, a note about plums, saved today

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes about plums: the plum tree in the…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes about plums: the plum tree in the…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Change a file's date” in “Tool to run”">

8. after: type “Documents/old-notes.txt” into “Path in the home folder”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/old-notes.txt” into “Path in the home folder”">

9. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “plums” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “plums” into “Search files by meaning”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: click “Any time”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Any time”">

14. after: click “Past week”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Past week”">

15. after: click “Past week”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Past week”">

**The screen it ended on**, after: click “Any time”

<img src="final.png" width="512" alt="the time menu keeps only recent files: the final screen">
