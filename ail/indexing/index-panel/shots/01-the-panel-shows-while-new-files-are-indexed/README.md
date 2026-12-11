# IndexPanel · the panel shows while new files are indexed

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the panel shows while new files are indexed
Given Valafind was up to date and the user saved 25 new notes in the home folder
When the user opens the launcher with nothing typed
Then the "Index" panel shows the tabs "Phase 1 · Frequently used" and "Phase 2 · Home folder" with a percentage,
the state "Indexing in the background" with the CPU and Disk meters
```

**Test data**

- typed “Notes/note01.txt” into “Path in the home folder, such as Docume…”
- typed “Note 1: groceries and weekend plans” into “Contents”
- typed “Notes/note02.txt” into “Path in the home folder, such as Docume…”
- typed “Note 2: call the plumber about the kitc…” into “Contents”
- typed “Notes/note03.txt” into “Path in the home folder, such as Docume…”
- typed “Note 3: book the dentist for next month” into “Contents”
- typed “Notes/note04.txt” into “Path in the home folder, such as Docume…”
- typed “Note 4: renew the library books” into “Contents”
- typed “Notes/note05.txt” into “Path in the home folder, such as Docume…”
- typed “Note 5: water the plants on the balcony” into “Contents”
- typed “Notes/note06.txt” into “Path in the home folder, such as Docume…”
- typed “Note 6: pick up the dry cleaning” into “Contents”
- typed “Notes/note07.txt” into “Path in the home folder, such as Docume…”
- typed “Note 7: send the birthday card to grand…” into “Contents”
- typed “Notes/note08.txt” into “Path in the home folder, such as Docume…”
- typed “Note 8: return the borrowed ladder to t…” into “Contents”

**Steps** (30)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Notes/note01.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Notes/note01.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Note 1: groceries and weekend plans” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Note 1: groceries and weekend plans” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Notes/note02.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Notes/note02.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Note 2: call the plumber about the kitc…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Note 2: call the plumber about the kitc…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: type “Notes/note03.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Notes/note03.txt” into “Path in the home folder, such as Docume…”">

9. before: type “Note 3: book the dentist for next month” into “Contents”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Note 3: book the dentist for next month” into “Contents”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: type “Notes/note04.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Notes/note04.txt” into “Path in the home folder, such as Docume…”">

12. before: type “Note 4: renew the library books” into “Contents”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “Note 4: renew the library books” into “Contents”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 0.8 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 0.8 s">

15. before: type “Notes/note05.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “Notes/note05.txt” into “Path in the home folder, such as Docume…”">

16. before: type “Note 5: water the plants on the balcony” into “Contents”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “Note 5: water the plants on the balcony” into “Contents”">

17. before: click “Run tool”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Run tool”">

18. before: wait 0.8 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 0.8 s">

19. before: type “Notes/note06.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “Notes/note06.txt” into “Path in the home folder, such as Docume…”">

20. before: type “Note 6: pick up the dry cleaning” into “Contents”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “Note 6: pick up the dry cleaning” into “Contents”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. before: wait 0.8 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 0.8 s">

23. before: type “Notes/note07.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-23.png" width="320" alt="step 23: before: type “Notes/note07.txt” into “Path in the home folder, such as Docume…”">

24. before: type “Note 7: send the birthday card to grand…” into “Contents”<br>
   <img src="step-24.png" width="320" alt="step 24: before: type “Note 7: send the birthday card to grand…” into “Contents”">

25. before: click “Run tool”<br>
   <img src="step-25.png" width="320" alt="step 25: before: click “Run tool”">

26. before: wait 0.8 s<br>
   <img src="step-26.png" width="320" alt="step 26: before: wait 0.8 s">

27. before: type “Notes/note08.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-27.png" width="320" alt="step 27: before: type “Notes/note08.txt” into “Path in the home folder, such as Docume…”">

28. before: type “Note 8: return the borrowed ladder to t…” into “Contents”<br>
   <img src="step-28.png" width="320" alt="step 28: before: type “Note 8: return the borrowed ladder to t…” into “Contents”">

29. before: click “Run tool”<br>
   <img src="step-29.png" width="320" alt="step 29: before: click “Run tool”">

30. before: wait 0.8 s<br>
   <img src="step-30.png" width="320" alt="step 30: before: wait 0.8 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the panel shows while new files are indexed: the final screen">
