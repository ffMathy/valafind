# StageCards · the stages count the files of the phase under way

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the stages count the files of the phase under way
Given the user saved 25 new notes in the home folder
When the user opens the launcher with nothing typed while they are indexed
Then under the tab of the phase under way are the stages "Documents", "Pictures", "Audio" and "Video", each "Stage 1
of 4" to "Stage 4 of 4", with how many of its files are done, such as "16 of 26", growing as files are done
```

**Test data**

- typed “Documents/note01.txt” into “Path in the home folder, such as Docume…”
- typed “Note 1: groceries and errands for the w…” into “Contents”
- typed “Documents/note02.txt” into “Path in the home folder, such as Docume…”
- typed “Note 2: ideas for the garden in spring.” into “Contents”
- typed “Documents/note03.txt” into “Path in the home folder, such as Docume…”
- typed “Note 3: books to read this winter.” into “Contents”
- typed “Documents/note04.txt” into “Path in the home folder, such as Docume…”
- typed “Note 4: plans for the weekend trip.” into “Contents”
- typed “Documents/note05.txt” into “Path in the home folder, such as Docume…”
- typed “Note 5: recipes to try for dinner.” into “Contents”
- typed “Documents/note06.txt” into “Path in the home folder, such as Docume…”
- typed “Note 6: questions for the next doctor v…” into “Contents”
- typed “Documents/note07.txt” into “Path in the home folder, such as Docume…”
- typed “Note 7: gift ideas for the family.” into “Contents”
- typed “Documents/note08.txt” into “Path in the home folder, such as Docume…”
- typed “Note 8: things to fix around the house.” into “Contents”

**Steps** (30)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/note01.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/note01.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Note 1: groceries and errands for the w…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Note 1: groceries and errands for the w…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/note02.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/note02.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Note 2: ideas for the garden in spring.” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Note 2: ideas for the garden in spring.” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1 s">

8. before: type “Documents/note03.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Documents/note03.txt” into “Path in the home folder, such as Docume…”">

9. before: type “Note 3: books to read this winter.” into “Contents”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Note 3: books to read this winter.” into “Contents”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: type “Documents/note04.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Documents/note04.txt” into “Path in the home folder, such as Docume…”">

12. before: type “Note 4: plans for the weekend trip.” into “Contents”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “Note 4: plans for the weekend trip.” into “Contents”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 1 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1 s">

15. before: type “Documents/note05.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “Documents/note05.txt” into “Path in the home folder, such as Docume…”">

16. before: type “Note 5: recipes to try for dinner.” into “Contents”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “Note 5: recipes to try for dinner.” into “Contents”">

17. before: click “Run tool”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Run tool”">

18. before: wait 1 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 1 s">

19. before: type “Documents/note06.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “Documents/note06.txt” into “Path in the home folder, such as Docume…”">

20. before: type “Note 6: questions for the next doctor v…” into “Contents”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “Note 6: questions for the next doctor v…” into “Contents”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. before: wait 1 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 1 s">

23. before: type “Documents/note07.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-23.png" width="320" alt="step 23: before: type “Documents/note07.txt” into “Path in the home folder, such as Docume…”">

24. before: type “Note 7: gift ideas for the family.” into “Contents”<br>
   <img src="step-24.png" width="320" alt="step 24: before: type “Note 7: gift ideas for the family.” into “Contents”">

25. before: click “Run tool”<br>
   <img src="step-25.png" width="320" alt="step 25: before: click “Run tool”">

26. before: wait 1 s<br>
   <img src="step-26.png" width="320" alt="step 26: before: wait 1 s">

27. before: type “Documents/note08.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-27.png" width="320" alt="step 27: before: type “Documents/note08.txt” into “Path in the home folder, such as Docume…”">

28. before: type “Note 8: things to fix around the house.” into “Contents”<br>
   <img src="step-28.png" width="320" alt="step 28: before: type “Note 8: things to fix around the house.” into “Contents”">

29. before: click “Run tool”<br>
   <img src="step-29.png" width="320" alt="step 29: before: click “Run tool”">

30. before: wait 1 s<br>
   <img src="step-30.png" width="320" alt="step 30: before: wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the stages count the files of the phase under way: the final screen">
