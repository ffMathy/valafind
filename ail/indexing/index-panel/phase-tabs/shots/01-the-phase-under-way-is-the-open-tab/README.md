# PhaseTabs · the phase under way is the open tab

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the phase under way is the open tab
Given Valafind indexes the home folder, no file was used recently, and the user saved 25 new notes in it
When the user opens the launcher with nothing typed while they are indexed
Then the tabs read "Phase 1 · Frequently used" with a check and "0 of 0 · done", and "Phase 2 · Home folder" with
"Now", a percentage and a caption such as "16 of 26 · indexing"
And the line above the stages reads "Everything else, in the same order."
```

**Test data**

- typed “Notes/note01.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 1: ideas for the garden pr…” into “Contents”
- typed “Notes/note02.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 2: budget for the garden p…” into “Contents”
- typed “Notes/note03.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 3: watering schedule for t…” into “Contents”
- typed “Notes/note04.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 4: seeds to order for the …” into “Contents”
- typed “Notes/note05.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 5: tools to borrow for the…” into “Contents”
- typed “Notes/note06.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 6: compost bins and where …” into “Contents”
- typed “Notes/note07.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 7: fence repairs along the…” into “Contents”
- typed “Notes/note08.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 8: paint colours for the g…” into “Contents”
- typed “Notes/note09.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 9: lighting along the gard…” into “Contents”
- typed “Notes/note10.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting note 10: a bench under the appl…” into “Contents”

**Steps** (30)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Notes/note01.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Notes/note01.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Meeting note 1: ideas for the garden pr…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Meeting note 1: ideas for the garden pr…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Notes/note02.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Notes/note02.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Meeting note 2: budget for the garden p…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Meeting note 2: budget for the garden p…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “Notes/note03.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Notes/note03.txt” into “Path in the home folder, such as Docume…”">

8. before: type “Meeting note 3: watering schedule for t…” into “Contents”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Meeting note 3: watering schedule for t…” into “Contents”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: type “Notes/note04.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Notes/note04.txt” into “Path in the home folder, such as Docume…”">

11. before: type “Meeting note 4: seeds to order for the …” into “Contents”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Meeting note 4: seeds to order for the …” into “Contents”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: type “Notes/note05.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “Notes/note05.txt” into “Path in the home folder, such as Docume…”">

14. before: type “Meeting note 5: tools to borrow for the…” into “Contents”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “Meeting note 5: tools to borrow for the…” into “Contents”">

15. before: click “Run tool”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Run tool”">

16. before: type “Notes/note06.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “Notes/note06.txt” into “Path in the home folder, such as Docume…”">

17. before: type “Meeting note 6: compost bins and where …” into “Contents”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “Meeting note 6: compost bins and where …” into “Contents”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: type “Notes/note07.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “Notes/note07.txt” into “Path in the home folder, such as Docume…”">

20. before: type “Meeting note 7: fence repairs along the…” into “Contents”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “Meeting note 7: fence repairs along the…” into “Contents”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. before: type “Notes/note08.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-22.png" width="320" alt="step 22: before: type “Notes/note08.txt” into “Path in the home folder, such as Docume…”">

23. before: type “Meeting note 8: paint colours for the g…” into “Contents”<br>
   <img src="step-23.png" width="320" alt="step 23: before: type “Meeting note 8: paint colours for the g…” into “Contents”">

24. before: click “Run tool”<br>
   <img src="step-24.png" width="320" alt="step 24: before: click “Run tool”">

25. before: type “Notes/note09.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-25.png" width="320" alt="step 25: before: type “Notes/note09.txt” into “Path in the home folder, such as Docume…”">

26. before: type “Meeting note 9: lighting along the gard…” into “Contents”<br>
   <img src="step-26.png" width="320" alt="step 26: before: type “Meeting note 9: lighting along the gard…” into “Contents”">

27. before: click “Run tool”<br>
   <img src="step-27.png" width="320" alt="step 27: before: click “Run tool”">

28. before: type “Notes/note10.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-28.png" width="320" alt="step 28: before: type “Notes/note10.txt” into “Path in the home folder, such as Docume…”">

29. before: type “Meeting note 10: a bench under the appl…” into “Contents”<br>
   <img src="step-29.png" width="320" alt="step 29: before: type “Meeting note 10: a bench under the appl…” into “Contents”">

30. before: click “Run tool”<br>
   <img src="step-30.png" width="320" alt="step 30: before: click “Run tool”">

**The screen it ended on**

<img src="final.png" width="480" alt="the phase under way is the open tab: the final screen">
