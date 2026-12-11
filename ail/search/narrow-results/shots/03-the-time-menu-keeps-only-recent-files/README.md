# NarrowResults · the time menu keeps only recent files

✅ **Holds.** After picking "Past week" the menu's button read "Past week" and only new-notes.txt was listed (1 result), with old-notes.txt not listed. After picking "Any time" the list shows 2 results again: old-notes.txt, dated "~/Documents · 3 Mar 2020", and new-notes.txt, dated "Today 08:42".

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
- typed “Notes about plums: we picked ripe plums…” into “Contents”
- typed “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/old-notes.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “plums” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- note Documents/old-notes.txt "Notes about plums: we picked ripe plums from the orchard and made plum jam.", its date changed to 2020-03-03 10:00
- note Documents/new-notes.txt with the same plums text, saved today

**Steps** (40)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/old-notes.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes about plums: we picked ripe plums…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes about plums: we picked ripe plums…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/new-notes.txt” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1 s after click “Run tool”">

8. 👁 watched, choose “Change a file's date” in “Tool to run”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, choose “Change a file's date” in “Tool to run”">

9. before: type “Documents/old-notes.txt” into “Path in the home folder”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Documents/old-notes.txt” into “Path in the home folder”">

10. before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

11. before: click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Run tool”">

12. before: wait 1.5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 1.5 s">

13. before: type “plums” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “plums” into “Search files by meaning”">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

15. before: click “Any time”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Any time”">

16. before: click “Past week”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Past week”">

17. before: click “Any time”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Any time”">

18. before: click “Any time”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Any time”">

19. 👁 watched, 0.5 s after click “Any time”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 0.5 s after click “Any time”">

20. 👁 watched, 1.1 s after click “Any time”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 1.1 s after click “Any time”">

21. 👁 watched, press Enter on “Any time”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, press Enter on “Any time”">

22. 👁 watched, 0.5 s after press Enter on “Any time”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 0.5 s after press Enter on “Any time”">

23. 👁 watched, 1 s after press Enter on “Any time”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 1 s after press Enter on “Any time”">

24. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

25. before: click “Tap”<br>
   <img src="step-25.png" width="320" alt="step 25: before: click “Tap”">

26. before: wait 1.5 s<br>
   <img src="step-26.png" width="320" alt="step 26: before: wait 1.5 s">

27. before: click “Any time”<br>
   <img src="step-27.png" width="320" alt="step 27: before: click “Any time”">

28. 👁 watched, 0.6 s after click “Any time”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 0.6 s after click “Any time”">

29. 👁 watched, 1.1 s after click “Any time”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 1.1 s after click “Any time”">

30. 👁 watched, click “Past week”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, click “Past week”">

31. 👁 watched, 0.6 s after click “Past week”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 0.6 s after click “Past week”">

32. 👁 watched, 1 s after click “Past week”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 1 s after click “Past week”">

33. 👁 watched, click “Past week”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, click “Past week”">

34. 👁 watched, 0.6 s after click “Past week”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 0.6 s after click “Past week”">

35. 👁 watched, 1 s after click “Past week”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 1 s after click “Past week”">

36. 👁 watched, click “Any time”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, click “Any time”">

37. 👁 watched, 0.6 s after click “Any time”<br>
   <img src="step-37.png" width="320" alt="step 37: 👁 watched, 0.6 s after click “Any time”">

38. 👁 watched, 1 s after click “Any time”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 1 s after click “Any time”">

39. 👁 watched, 1.5 s after click “Any time”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, 1.5 s after click “Any time”">

40. 👁 watched, 2 s after click “Any time”<br>
   <img src="step-40.png" width="320" alt="step 40: 👁 watched, 2 s after click “Any time”">

**The screen it ended on**

<img src="final.png" width="480" alt="the time menu keeps only recent files: the final screen">
