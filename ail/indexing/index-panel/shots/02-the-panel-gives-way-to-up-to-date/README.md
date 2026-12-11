# IndexPanel · the panel gives way to "Up to date"

✅ **Holds.** After saving 5 notes in ~/Notes2, the Index panel showed while they were indexed; my step-7 note records this, though those screens are no longer in front of me. Afterwards, with the search box kept empty, the launcher shows no 'Index' panel between the results and the filter chips. The footer reads "Up to date" (the paragraph 'Up to date' is in the accessibility tree and shows at the bottom of the window).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the panel gives way to "Up to date"
Given the user saved a handful of new notes (such as 5), and the panel shows while they are indexed
When the last of them is done (a minute or two; keep the search box empty, or indexing holds back)
Then the panel is gone and the footer reads "Up to date"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “5” into “How many, such as 200”
- typed “Notes2” into “Folder in the home folder, such as Notes”
- 5 new text notes saved in ~/Notes2 through the desktop tool "Save many text files" (and 5 earlier in ~/Notes)

**Steps** (33)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “5” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “5” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 4.1 s after click “Run tool”">

9. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 5 s after click “Run tool”">

10. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 6 s after click “Run tool”">

11. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 7 s after click “Run tool”">

12. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 8 s after click “Run tool”">

13. 👁 watched, 9 s after click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 9 s after click “Run tool”">

14. 👁 watched, 10 s after click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 10 s after click “Run tool”">

15. before: wait 3 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 3 s">

16. 👁 watched, 2 s after wait 3 s<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 2 s after wait 3 s">

17. 👁 watched, 4.1 s after wait 3 s<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 4.1 s after wait 3 s">

18. 👁 watched, 6 s after wait 3 s<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 6 s after wait 3 s">

19. 👁 watched, 8 s after wait 3 s<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 8 s after wait 3 s">

20. 👁 watched, type “Notes2” into “Folder in the home folder, such as Notes”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, type “Notes2” into “Folder in the home folder, such as Notes”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 0.8 s after click “Run tool”">

23. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 1.6 s after click “Run tool”">

24. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 2.5 s after click “Run tool”">

25. 👁 watched, 3.3 s after click “Run tool”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 3.3 s after click “Run tool”">

26. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 4.1 s after click “Run tool”">

27. 👁 watched, 4.8 s after click “Run tool”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 4.8 s after click “Run tool”">

28. 👁 watched, 5.6 s after click “Run tool”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 5.6 s after click “Run tool”">

29. 👁 watched, 6.4 s after click “Run tool”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 6.4 s after click “Run tool”">

30. 👁 watched, 7.3 s after click “Run tool”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 7.3 s after click “Run tool”">

31. 👁 watched, wait 1 s<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, wait 1 s">

32. 👁 watched, 5 s after wait 1 s<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 5 s after wait 1 s">

33. 👁 watched, 10 s after wait 1 s<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 10 s after wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the panel gives way to &quot;Up to date&quot;: the final screen">
