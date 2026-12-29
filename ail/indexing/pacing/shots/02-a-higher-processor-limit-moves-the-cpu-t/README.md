# Pacing · a higher processor limit moves the CPU target

✅ **Holds.** With Maximum CPU saved at 50% (four right-arrow taps from 30%) and 300 new notes being indexed ("Indexing in the background", Documents 10 of 12), pointing at the CPU meter in the index panel shows a tooltip that reads "Target 45%".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a higher processor limit moves the CPU target
Given the user opened Settings, moved "Maximum CPU" from 30 % to 50 % (the arrow keys move it 5 % a press, so
four presses of the right arrow, and no more) and pressed Save
When the user then saves 300 new notes, so indexing is under way and the launcher shows the index panel
And, while they are indexed, points at the CPU meter in the index panel (the progress bar "CPU", beside its label)
Then a tooltip reads "Target 45%"
```

**Test data**

- typed “Right” into “Keys to hold, such as ctrl+v”
- chose “Save many text files” in “Tool to run”
- typed “Documents/PacingNotes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- Maximum CPU moved from 30% to 50% in Settings and saved
- 300 new notes saved in ~/Documents/PacingNotes

**Steps** (34)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: press Control+, on “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press Control+, on “Search files by meaning”">

5. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press ArrowRight on “Maximum CPU percent”">

6. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press ArrowRight on “Maximum CPU percent”">

7. after: click “Cancel”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Cancel”">

8. after: click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tray icon”">

9. after: press Control+, on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Control+, on “Search files by meaning”">

10. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press ArrowRight on “Maximum CPU percent”">

11. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press ArrowRight on “Maximum CPU percent”">

12. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press ArrowRight on “Maximum CPU percent”">

13. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press ArrowRight on “Maximum CPU percent”">

14. after: click “Cancel”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Cancel”">

15. after: click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tray icon”">

16. after: press Control+, on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Control+, on “Search files by meaning”">

17. after: press Shift on “Maximum CPU percent”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Shift on “Maximum CPU percent”">

18. after: type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “Right” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: click “Save”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Save”">

24. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-24.png" width="512" alt="step 24: after: choose “Save many text files” in “Tool to run”">

25. after: type “Documents/PacingNotes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “Documents/PacingNotes” into “Folder in the home folder, such as Notes”">

26. after: type “300” into “How many, such as 200”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “300” into “How many, such as 200”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: click “Tray icon”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tray icon”">

29. 👁 watched, 0.6 s after hover over “CPU”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 0.6 s after hover over “CPU”">

30. 👁 watched, 1.1 s after hover over “CPU”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.1 s after hover over “CPU”">

31. 👁 watched, 1.5 s after hover over “CPU”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.5 s after hover over “CPU”">

32. 👁 watched, 2.1 s after hover over “CPU”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2.1 s after hover over “CPU”">

33. 👁 watched, 2.6 s after hover over “CPU”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2.6 s after hover over “CPU”">

34. 👁 watched, 3.1 s after hover over “CPU”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 3.1 s after hover over “CPU”">

**The screen it ended on**, after: hover over “CPU”

<img src="final.png" width="512" alt="a higher processor limit moves the CPU target: the final screen">
