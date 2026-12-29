# NarrowResults · the time menu keeps only recent files

✅ **Holds.** After picking "Past week", the menu's button read "Past week" and only "new-notes.txt" was listed, not "old-notes.txt". After picking "Any time", the button reads "Any time" and "old-notes.txt" is listed again, dated "3 Mar 2020", alongside "new-notes.txt" (2 results).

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
- typed “Plums from the old orchard: the plums w…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/old-notes.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- chose “Save a text file” in “Tool to run”
- typed “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Plums for the new jam: buy ripe plums a…” into “Contents”
- typed “plums” into “Search files by meaning”
- ~/Documents/old-notes.txt, a note about plums from the old orchard, its date set to 2020-03-03 10:00
- ~/Documents/new-notes.txt, a note about plums for the new jam, saved today

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Plums from the old orchard: the plums w…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Plums from the old orchard: the plums w…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Change a file's date” in “Tool to run”">

6. after: type “Documents/old-notes.txt” into “Path in the home folder”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/old-notes.txt” into “Path in the home folder”">

7. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Save a text file” in “Tool to run”">

10. after: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”">

11. after: type “Plums for the new jam: buy ripe plums a…” into “Contents”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Plums for the new jam: buy ripe plums a…” into “Contents”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “plums” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “plums” into “Search files by meaning”">

14. after: wait 3 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 3 s">

15. after: click “Any time”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Any time”">

16. after: click “Past week”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Past week”">

17. after: click “Past week”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Past week”">

18. after: click “Any time”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Any time”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="the time menu keeps only recent files: the final screen">
