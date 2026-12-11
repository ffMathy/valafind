# NarrowResults · the time menu keeps only recent files

✅ **Holds.** With "Past week" picked, the time button read "Past week" and the list showed "1 result": only new-notes.txt (~/Documents · Today 06:40), with no old-notes.txt. After picking "Any time" the button reads "Any time", the heading says "2 results", and old-notes.txt is listed again as "~/Documents · 3 Mar 2020".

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
- chose “Change a file's date” in “Tool to run”
- typed “Documents/old-notes.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- chose “Save a text file” in “Tool to run”
- typed “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”
- typed “plums” into “Search files by meaning”
- a note ~/Documents/old-notes.txt about plums, its date changed to 2020-03-03 10:00
- a note ~/Documents/new-notes.txt about plums, saved today

**Steps** (48)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes about plums: the plum tree in the…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes about plums: the plum tree in the…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Change a file's date” in “Tool to run”">

5. before: type “Documents/old-notes.txt” into “Path in the home folder”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Documents/old-notes.txt” into “Path in the home folder”">

6. before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1.5 s">

9. before: choose “Save a text file” in “Tool to run”<br>
   <img src="step-09.png" width="320" alt="step 9: before: choose “Save a text file” in “Tool to run”">

10. before: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”">

11. before: type “Notes about plums: the plum tree in the…” into “Contents”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Notes about plums: the plum tree in the…” into “Contents”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: wait 1.5 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 1.5 s">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

15. before: click “Any time”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Any time”">

16. before: click “Any time”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Any time”">

17. before: click “Past week”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Past week”">

18. before: click “Any time”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Any time”">

19. 👁 watched, 0.4 s after click “Any time”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 0.4 s after click “Any time”">

20. 👁 watched, 0.8 s after click “Any time”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 0.8 s after click “Any time”">

21. 👁 watched, 1.2 s after click “Any time”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 1.2 s after click “Any time”">

22. 👁 watched, 1.6 s after click “Any time”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 1.6 s after click “Any time”">

23. 👁 watched, press Enter on “Any time”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, press Enter on “Any time”">

24. 👁 watched, 0.4 s after press Enter on “Any time”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 0.4 s after press Enter on “Any time”">

25. 👁 watched, 0.8 s after press Enter on “Any time”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 0.8 s after press Enter on “Any time”">

26. 👁 watched, 1.2 s after press Enter on “Any time”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 1.2 s after press Enter on “Any time”">

27. 👁 watched, 1.6 s after press Enter on “Any time”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 1.6 s after press Enter on “Any time”">

28. 👁 watched, press ArrowDown on “Any time”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, press ArrowDown on “Any time”">

29. 👁 watched, 0.5 s after press ArrowDown on “Any time”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 0.5 s after press ArrowDown on “Any time”">

30. 👁 watched, 0.8 s after press ArrowDown on “Any time”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 0.8 s after press ArrowDown on “Any time”">

31. 👁 watched, 1.3 s after press ArrowDown on “Any time”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 1.3 s after press ArrowDown on “Any time”">

32. 👁 watched, 1.6 s after press ArrowDown on “Any time”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 1.6 s after press ArrowDown on “Any time”">

33. 👁 watched, click “Any time”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, click “Any time”">

34. 👁 watched, 0.3 s after click “Any time”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 0.3 s after click “Any time”">

35. 👁 watched, 0.5 s after click “Any time”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 0.5 s after click “Any time”">

36. 👁 watched, 0.8 s after click “Any time”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, 0.8 s after click “Any time”">

37. 👁 watched, 1 s after click “Any time”<br>
   <img src="step-37.png" width="320" alt="step 37: 👁 watched, 1 s after click “Any time”">

38. 👁 watched, 1.3 s after click “Any time”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 1.3 s after click “Any time”">

39. 👁 watched, click “Past week”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, click “Past week”">

40. before: click “Past week”<br>
   <img src="step-40.png" width="320" alt="step 40: before: click “Past week”">

41. before: click “Past week”<br>
   <img src="step-41.png" width="320" alt="step 41: before: click “Past week”">

42. 👁 watched, 0.5 s after click “Past week”<br>
   <img src="step-42.png" width="320" alt="step 42: 👁 watched, 0.5 s after click “Past week”">

43. 👁 watched, 1 s after click “Past week”<br>
   <img src="step-43.png" width="320" alt="step 43: 👁 watched, 1 s after click “Past week”">

44. 👁 watched, click “Any time”<br>
   <img src="step-44.png" width="320" alt="step 44: 👁 watched, click “Any time”">

45. 👁 watched, 0.5 s after click “Any time”<br>
   <img src="step-45.png" width="320" alt="step 45: 👁 watched, 0.5 s after click “Any time”">

46. 👁 watched, 1.1 s after click “Any time”<br>
   <img src="step-46.png" width="320" alt="step 46: 👁 watched, 1.1 s after click “Any time”">

47. 👁 watched, 1.5 s after click “Any time”<br>
   <img src="step-47.png" width="320" alt="step 47: 👁 watched, 1.5 s after click “Any time”">

48. 👁 watched, 2 s after click “Any time”<br>
   <img src="step-48.png" width="320" alt="step 48: 👁 watched, 2 s after click “Any time”">

**The screen it ended on**

<img src="final.png" width="480" alt="the time menu keeps only recent files: the final screen">
