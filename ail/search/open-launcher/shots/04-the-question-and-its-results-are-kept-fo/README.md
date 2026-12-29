# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** After Esc and Ctrl+Alt+Space the launcher showed the question "note" highlighted as selected, with the same 5 results in the same order (note-4, note-5, note-2, note-3, note-1) and note-5.txt still chosen. Typing "g" without clicking the box replaced the question: the search box now reads "g", not "noteg".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the question and its results are kept for the next time
Given the user searched for something and closed the launcher with Esc
When the user presses Ctrl+Alt+Space
Then the launcher shows the same question, selected, and the same results with the same one chosen
And typing replaces the question
```

**Test data**

- chose “List the home folder” in “Tool to run”
- typed “garden” into “Search files by meaning”
- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “5” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “note” into “Search files by meaning”
- typed “g” into “Keys to hold, such as ctrl+v”
- 5 text files, note-1.txt to note-5.txt, saved in ~/Notes
- Maximum CPU and Maximum disk busy raised to 100% in the settings so that indexing would finish
- a search for "note" with the second result, note-5.txt, chosen before closing with Esc

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “garden” into “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “garden” into “Search files by meaning”">

5. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save many text files” in “Tool to run”">

6. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Notes” into “Folder in the home folder, such as Notes”">

7. after: type “5” into “How many, such as 200”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “5” into “How many, such as 200”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 8 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 8 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: click “Index status and preferences”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Index status and preferences”">

13. after: press End on “Maximum CPU percent”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press End on “Maximum CPU percent”">

14. after: press End on “Maximum disk busy percent”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press End on “Maximum disk busy percent”">

15. after: click “Save”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Save”">

16. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “note” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “note” into “Search files by meaning”">

19. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press ArrowDown on “Search files by meaning”">

20. after: press Escape on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: press Escape on “Search files by meaning”">

21. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Tap”">

22. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Tap”">

23. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Tap”">

24. 👁 watched, type “g” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, type “g” into “Keys to hold, such as ctrl+v”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Tap”">

27. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after click “Tap”">

28. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Tap”">

29. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
