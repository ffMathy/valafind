# Pacing · the meters mark the targets of the default limits

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the meters mark the targets of the default limits
Given the limits in Settings are 30 % processor and 25 % disk busy, as they start
And the user saved new files, so indexing is under way and the launcher shows the index panel
When the user points at the CPU meter
Then a tooltip reads "Target 27%"
When the user points at the Disk meter
Then a tooltip reads "Target 22%"
```

**Test data**

- typed “Documents/pacing-notes-1.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on pacing the indexer: it steers …” into “Contents”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “Documents/pacing-notes-2.txt” into “Path in the home folder, such as Docume…”
- typed “Documents/pacing-notes-3.txt” into “Path in the home folder, such as Docume…”
- typed “Documents/pacing-notes-4.txt” into “Path in the home folder, such as Docume…”

**Steps** (41)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/pacing-notes-1.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/pacing-notes-1.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on pacing the indexer: it steers …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on pacing the indexer: it steers …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: click “Cancel”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Cancel”">

5. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

6. before: click “Tap”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Tap”">

7. before: click “Tray icon”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Tray icon”">

8. before: click “Up to date”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Up to date”">

9. before: type “Documents/pacing-notes-2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Documents/pacing-notes-2.txt” into “Path in the home folder, such as Docume…”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 1.1 s after click “Run tool”">

12. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 2.1 s after click “Run tool”">

13. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 3.1 s after click “Run tool”">

14. 👁 watched, click “Index status and preferences”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, click “Index status and preferences”">

15. before: hover over “CPU”<br>
   <img src="step-15.png" width="320" alt="step 15: before: hover over “CPU”">

16. before: click “Cancel”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Cancel”">

17. before: click “Tap”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Tap”">

18. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 0.5 s after click “Tap”">

19. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 1 s after click “Tap”">

20. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 1.5 s after click “Tap”">

21. 👁 watched, click “Tray icon”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, click “Tray icon”">

22. before: type “Documents/pacing-notes-3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-22.png" width="320" alt="step 22: before: type “Documents/pacing-notes-3.txt” into “Path in the home folder, such as Docume…”">

23. before: click “Run tool”<br>
   <img src="step-23.png" width="320" alt="step 23: before: click “Run tool”">

24. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 0.5 s after click “Run tool”">

25. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 1 s after click “Run tool”">

26. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 1.5 s after click “Run tool”">

27. 👁 watched, click “Index status and preferences”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, click “Index status and preferences”">

28. before: click “Index status and preferences”<br>
   <img src="step-28.png" width="320" alt="step 28: before: click “Index status and preferences”">

29. before: click “Cancel”<br>
   <img src="step-29.png" width="320" alt="step 29: before: click “Cancel”">

30. before: click “Tap”<br>
   <img src="step-30.png" width="320" alt="step 30: before: click “Tap”">

31. 👁 watched, 0.8 s after click “Tap”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 0.8 s after click “Tap”">

32. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 1.5 s after click “Tap”">

33. 👁 watched, 2.3 s after click “Tap”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 2.3 s after click “Tap”">

34. 👁 watched, type “Documents/pacing-notes-4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, type “Documents/pacing-notes-4.txt” into “Path in the home folder, such as Docume…”">

35. before: click “Run tool”<br>
   <img src="step-35.png" width="320" alt="step 35: before: click “Run tool”">

36. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, 0.6 s after click “Run tool”">

37. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-37.png" width="320" alt="step 37: 👁 watched, 1.1 s after click “Run tool”">

38. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 1.6 s after click “Run tool”">

39. 👁 watched, click “Index status and preferences”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, click “Index status and preferences”">

40. before: hover over “CPU”<br>
   <img src="step-40.png" width="320" alt="step 40: before: hover over “CPU”">

41. before: wait 1 s<br>
   <img src="step-41.png" width="320" alt="step 41: before: wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the meters mark the targets of the default limits: the final screen">
