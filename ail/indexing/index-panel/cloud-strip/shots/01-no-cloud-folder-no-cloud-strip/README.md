# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** Opened with Ctrl+Alt+Space and nothing typed, the launcher shows "Indexing in the background" and Phase 2 "19 of 21 · indexing". The four stage cards (Documents, Pictures, Audio, Video) show only their status, counts and percentages: none says "from the cloud", and there is no line about cloud files under them. The visible part of the home listing showed only ~/Notes files and no cloud folder; the listing was cut off in the status.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no cloud folder, no cloud strip
Given the home folder holds no cloud folder, and the user saved 300 new notes in it
When the user opens the launcher with nothing typed while they are indexed
Then the panel shows no line about cloud files, and no stage says "from the cloud"
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 300 new text notes saved in ~/Notes, a plain folder that is not a cloud folder

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save many text files” in “Tool to run”">

5. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Notes” into “Folder in the home folder, such as Notes”">

6. after: type “300” into “How many, such as 200”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “300” into “How many, such as 200”">

7. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Run tool”">

8. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Run tool”">

9. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Run tool”">

10. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Run tool”">

11. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after click “Run tool”">

12. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.1 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. 👁 watched, 0.5 s after choose “List the home folder” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after choose “List the home folder” in “Tool to run”">

15. 👁 watched, 1 s after choose “List the home folder” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after choose “List the home folder” in “Tool to run”">

16. 👁 watched, 1.6 s after choose “List the home folder” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after choose “List the home folder” in “Tool to run”">

17. 👁 watched, 2.1 s after choose “List the home folder” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after choose “List the home folder” in “Tool to run”">

18. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “List the home folder” in “Tool to run”">

19. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Run tool”">

20. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Run tool”">

21. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Run tool”">

22. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Run tool”">

23. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.6 s after click “Run tool”">

24. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3 s after click “Run tool”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. after: click “Close”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Close”">

27. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

28. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.5 s after click “Tap”">

29. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1 s after click “Tap”">

30. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.6 s after click “Tap”">

31. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2 s after click “Tap”">

32. 👁 watched, 2.6 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2.6 s after click “Tap”">

33. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 3 s after click “Tap”">

34. 👁 watched, 3.5 s after click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 3.5 s after click “Tap”">

35. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 4 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="no cloud folder, no cloud strip: the final screen">
