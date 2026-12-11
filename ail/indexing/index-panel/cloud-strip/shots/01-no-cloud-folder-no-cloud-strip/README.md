# CloudStrip · no cloud folder, no cloud strip

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no cloud folder, no cloud strip
Given the home folder holds no cloud folder, and the user saved 25 new notes in it
When the user opens the launcher with nothing typed while they are indexed
Then the panel shows no line about cloud files, and no stage says "from the cloud"
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Notes/note01.txt” into “Path in the home folder, such as Docume…”
- typed “Note 1: grocery list and weekend plans” into “Contents”
- typed “Notes/note02.txt” into “Path in the home folder, such as Docume…”
- typed “Note 2: call the plumber about the kitc…” into “Contents”
- typed “Notes/note03.txt” into “Path in the home folder, such as Docume…”
- typed “Note 3: book the dentist for next Tuesd…” into “Contents”
- typed “Notes/note04.txt” into “Path in the home folder, such as Docume…”
- typed “Note 4: renew the library books before …” into “Contents”
- typed “Notes/note05.txt” into “Path in the home folder, such as Docume…”
- typed “Note 5: water the plants and feed the c…” into “Contents”
- typed “Notes/note06.txt” into “Path in the home folder, such as Docume…”
- typed “Note 6: pick up the dry cleaning on Fri…” into “Contents”
- typed “Notes/note07.txt” into “Path in the home folder, such as Docume…”
- typed “Note 7: return the borrowed ladder to t…” into “Contents”

**Steps** (30)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “List the home folder” in “Tool to run”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: wait 1.5 s<br>
   <img src="step-03.png" width="320" alt="step 3: before: wait 1.5 s">

4. before: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Save a text file” in “Tool to run”">

5. before: type “Notes/note01.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Notes/note01.txt” into “Path in the home folder, such as Docume…”">

6. before: type “Note 1: grocery list and weekend plans” into “Contents”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “Note 1: grocery list and weekend plans” into “Contents”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: type “Notes/note02.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Notes/note02.txt” into “Path in the home folder, such as Docume…”">

9. before: type “Note 2: call the plumber about the kitc…” into “Contents”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Note 2: call the plumber about the kitc…” into “Contents”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: wait 1 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1 s">

12. before: type “Notes/note03.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “Notes/note03.txt” into “Path in the home folder, such as Docume…”">

13. before: type “Note 3: book the dentist for next Tuesd…” into “Contents”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “Note 3: book the dentist for next Tuesd…” into “Contents”">

14. before: click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Run tool”">

15. before: wait 1 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 1 s">

16. before: type “Notes/note04.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “Notes/note04.txt” into “Path in the home folder, such as Docume…”">

17. before: type “Note 4: renew the library books before …” into “Contents”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “Note 4: renew the library books before …” into “Contents”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: wait 1 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1 s">

20. before: type “Notes/note05.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “Notes/note05.txt” into “Path in the home folder, such as Docume…”">

21. before: type “Note 5: water the plants and feed the c…” into “Contents”<br>
   <img src="step-21.png" width="320" alt="step 21: before: type “Note 5: water the plants and feed the c…” into “Contents”">

22. before: click “Run tool”<br>
   <img src="step-22.png" width="320" alt="step 22: before: click “Run tool”">

23. before: wait 1 s<br>
   <img src="step-23.png" width="320" alt="step 23: before: wait 1 s">

24. before: type “Notes/note06.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-24.png" width="320" alt="step 24: before: type “Notes/note06.txt” into “Path in the home folder, such as Docume…”">

25. before: type “Note 6: pick up the dry cleaning on Fri…” into “Contents”<br>
   <img src="step-25.png" width="320" alt="step 25: before: type “Note 6: pick up the dry cleaning on Fri…” into “Contents”">

26. before: click “Run tool”<br>
   <img src="step-26.png" width="320" alt="step 26: before: click “Run tool”">

27. before: wait 1 s<br>
   <img src="step-27.png" width="320" alt="step 27: before: wait 1 s">

28. before: type “Notes/note07.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-28.png" width="320" alt="step 28: before: type “Notes/note07.txt” into “Path in the home folder, such as Docume…”">

29. before: type “Note 7: return the borrowed ladder to t…” into “Contents”<br>
   <img src="step-29.png" width="320" alt="step 29: before: type “Note 7: return the borrowed ladder to t…” into “Contents”">

30. before: click “Run tool”<br>
   <img src="step-30.png" width="320" alt="step 30: before: click “Run tool”">

**The screen it ended on**

<img src="final.png" width="480" alt="no cloud folder, no cloud strip: the final screen">
