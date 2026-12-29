# Pacing · a higher processor limit moves the CPU target

✅ **Holds.** With Maximum CPU moved from 30% to 50% by four right arrow presses and saved, and 300 new notes saved, the index panel shows "Indexing in the background" (Documents 12 of 14, Indexing now). Pointing at the CPU meter shows a tooltip that reads "Target 45%".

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

- typed “ctrl+comma” into “Keys to hold, such as ctrl+v”
- chose “Save many text files” in “Tool to run”
- typed “PacingNotes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- Maximum CPU set to 50% in Settings and saved (it was 30%)
- 300 new text notes saved in ~/PacingNotes

**Steps** (48)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: wait 2 s<br>
   <img src="step-04.png" width="512" alt="step 4: after: wait 2 s">

5. after: type “ctrl+comma” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+comma” into “Keys to hold, such as ctrl+v”">

6. after: click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tap”">

7. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press ArrowRight on “Maximum CPU percent”">

8. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press ArrowRight on “Maximum CPU percent”">

9. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press ArrowRight on “Maximum CPU percent”">

10. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press ArrowRight on “Maximum CPU percent”">

11. after: click “Cancel”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Cancel”">

12. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Tap”">

13. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Tap”">

14. 👁 watched, click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, click “Tray icon”">

15. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Tray icon”">

16. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after click “Tray icon”">

17. 👁 watched, click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, click “Tap”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Tap”">

20. 👁 watched, press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, press ArrowRight on “Maximum CPU percent”">

21. 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”">

22. 👁 watched, press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, press ArrowRight on “Maximum CPU percent”">

23. 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”">

24. 👁 watched, 2 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after press ArrowRight on “Maximum CPU percent”">

25. 👁 watched, press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, press ArrowRight on “Maximum CPU percent”">

26. 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”">

27. 👁 watched, 2 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after press ArrowRight on “Maximum CPU percent”">

28. 👁 watched, press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, press ArrowRight on “Maximum CPU percent”">

29. 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”">

30. 👁 watched, 2 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2 s after press ArrowRight on “Maximum CPU percent”">

31. 👁 watched, click “Save”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, click “Save”">

32. 👁 watched, 1 s after click “Save”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1 s after click “Save”">

33. 👁 watched, 2 s after click “Save”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Save”">

34. 👁 watched, choose “Save many text files” in “Tool to run”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, choose “Save many text files” in “Tool to run”">

35. after: click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tap”">

36. after: type “PacingNotes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “PacingNotes” into “Folder in the home folder, such as Notes”">

37. after: type “300” into “How many, such as 200”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “300” into “How many, such as 200”">

38. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1 s after click “Tray icon”">

39. 👁 watched, click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, click “Run tool”">

40. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1 s after click “Run tool”">

41. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 2 s after click “Run tool”">

42. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 3 s after click “Run tool”">

43. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 4 s after click “Run tool”">

44. after: click “Tray icon”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Tray icon”">

45. 👁 watched, 1.1 s after hover over “CPU”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1.1 s after hover over “CPU”">

46. 👁 watched, 2 s after hover over “CPU”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 2 s after hover over “CPU”">

47. 👁 watched, 3 s after hover over “CPU”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 3 s after hover over “CPU”">

48. 👁 watched, 4 s after hover over “CPU”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 4 s after hover over “CPU”">

**The screen it ended on**, after: hover over “CPU”

<img src="final.png" width="512" alt="a higher processor limit moves the CPU target: the final screen">
