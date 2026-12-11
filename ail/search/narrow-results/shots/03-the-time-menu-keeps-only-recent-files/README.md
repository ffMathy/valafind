# NarrowResults · the time menu keeps only recent files

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the time menu keeps only recent files
Given a note "old-notes.txt" last changed on 3 March 2020 and a note "new-notes.txt" changed today, both about plums
When the user searches for "plums" and picks "Past week" from the "Any time" menu
Then the menu's button reads "Past week", and "new-notes.txt" is listed but "old-notes.txt" is not
When the user picks "Any time"
Then "old-notes.txt" is listed again, dated "3 Mar 2020"
```

**Test data**

- typed “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about plums: the plum tree in the…” into “Contents”
- typed “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/old-notes.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/new-notes.txt” into “Path in the home folder, such as .confi…”
- typed “plums” into “Search files by meaning”

**Steps** (53)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes about plums: the plum tree in the…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes about plums: the plum tree in the…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 1 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1 s">

8. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Change a file's date” in “Tool to run”">

9. after: type “Documents/old-notes.txt” into “Path in the home folder”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/old-notes.txt” into “Path in the home folder”">

10. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1.5 s">

13. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Show a file of the home folder” in “Tool to run”">

14. after: type “Documents/new-notes.txt” into “Path in the home folder, such as .confi…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Documents/new-notes.txt” into “Path in the home folder, such as .confi…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 1 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 1 s">

17. after: wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 1.5 s">

18. after: click “Any time”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Any time”">

19. 👁 watched, 0.6 s after click “Any time”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Any time”">

20. 👁 watched, 1 s after click “Any time”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Any time”">

21. 👁 watched, click “Any time”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, click “Any time”">

22. 👁 watched, 0.6 s after click “Any time”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.6 s after click “Any time”">

23. 👁 watched, 1.1 s after click “Any time”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.1 s after click “Any time”">

24. 👁 watched, click “Any time”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, click “Any time”">

25. after: click “Any time”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Any time”">

26. 👁 watched, 0.4 s after press Enter on “Any time”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.4 s after press Enter on “Any time”">

27. 👁 watched, 0.9 s after press Enter on “Any time”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.9 s after press Enter on “Any time”">

28. 👁 watched, 1.3 s after press Enter on “Any time”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.3 s after press Enter on “Any time”">

29. 👁 watched, 1.7 s after press Enter on “Any time”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.7 s after press Enter on “Any time”">

30. 👁 watched, press ArrowDown on “Any time”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, press ArrowDown on “Any time”">

31. 👁 watched, 0.4 s after press ArrowDown on “Any time”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.4 s after press ArrowDown on “Any time”">

32. 👁 watched, 0.7 s after press ArrowDown on “Any time”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.7 s after press ArrowDown on “Any time”">

33. 👁 watched, 1 s after press ArrowDown on “Any time”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1 s after press ArrowDown on “Any time”">

34. 👁 watched, 1.3 s after press ArrowDown on “Any time”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.3 s after press ArrowDown on “Any time”">

35. 👁 watched, 1.6 s after press ArrowDown on “Any time”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.6 s after press ArrowDown on “Any time”">

36. 👁 watched, click “Any time”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, click “Any time”">

37. 👁 watched, 0.3 s after click “Any time”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.3 s after click “Any time”">

38. 👁 watched, 0.6 s after click “Any time”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.6 s after click “Any time”">

39. 👁 watched, 0.8 s after click “Any time”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 0.8 s after click “Any time”">

40. 👁 watched, 1.1 s after click “Any time”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.1 s after click “Any time”">

41. 👁 watched, 1.3 s after click “Any time”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1.3 s after click “Any time”">

42. 👁 watched, click “Past week”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, click “Past week”">

43. 👁 watched, 0.6 s after click “Past week”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 0.6 s after click “Past week”">

44. 👁 watched, 1.1 s after click “Past week”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.1 s after click “Past week”">

45. 👁 watched, wait 1.5 s<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, wait 1.5 s">

46. after: press Enter on “Any time”<br>
   <img src="step-46.png" width="512" alt="step 46: after: press Enter on “Any time”">

47. 👁 watched, 0.6 s after click “Past week”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.6 s after click “Past week”">

48. 👁 watched, 1.1 s after click “Past week”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1.1 s after click “Past week”">

49. 👁 watched, click “Any time”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, click “Any time”">

50. 👁 watched, 0.6 s after click “Any time”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 0.6 s after click “Any time”">

51. 👁 watched, 1.1 s after click “Any time”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 1.1 s after click “Any time”">

52. 👁 watched, 1.6 s after click “Any time”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1.6 s after click “Any time”">

53. 👁 watched, click “Any time”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, click “Any time”">

**The screen it ended on**, after: click “Past week”

<img src="final.png" width="512" alt="the time menu keeps only recent files: the final screen">
