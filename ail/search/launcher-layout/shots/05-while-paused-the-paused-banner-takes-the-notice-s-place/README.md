# LauncherLayout · while paused, the paused banner takes the notice's place

✅ **Holds.** Indexing was paused with 1 file still to index ("0 of 1 · paused"). After searching "the lease where we negotiated the deposit", the banner under the header reads "Indexing paused — 0% of your files are searchable" with a Resume button. "No matching files" shows below it, and no yellow "Indexing isn’t finished yet, so results may be incomplete" notice appears anywhere.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while paused, the paused banner takes the notice's place
Given the user paused indexing before every file was searchable
When the user searches for anything
Then the paused banner shows, with how much is searchable, and the yellow notice does not
```

**Test data**

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the flat lease: we negotiated …” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- indexing paused from the Main menu, then ~/Documents/lease-notes.txt saved so it stayed unindexed (0 of 1 files searchable)

**Steps** (46)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: click “Main menu”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Main menu”">

3. before: click “Pause indexing”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Pause indexing”">

4. before: click “Main menu”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Main menu”">

5. before: click “Main menu”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Main menu”">

6. 👁 watched, 0.6 s after click “Main menu”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 0.6 s after click “Main menu”">

7. 👁 watched, 1 s after click “Main menu”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1 s after click “Main menu”">

8. 👁 watched, 1.6 s after click “Main menu”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.6 s after click “Main menu”">

9. 👁 watched, 2 s after click “Main menu”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2 s after click “Main menu”">

10. before: click “Index status and preferences”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Index status and preferences”">

11. before: click “Tray icon”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Tray icon”">

12. 👁 watched, 0.6 s after click “Tray icon”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 0.6 s after click “Tray icon”">

13. 👁 watched, 1.1 s after click “Tray icon”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.1 s after click “Tray icon”">

14. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.5 s after click “Tray icon”">

15. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 2 s after click “Tray icon”">

16. before: click “Right-click the next click”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Right-click the next click”">

17. before: click “Tray icon”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Tray icon”">

18. 👁 watched, 0.6 s after click “Tray icon”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 0.6 s after click “Tray icon”">

19. 👁 watched, 1.1 s after click “Tray icon”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 1.1 s after click “Tray icon”">

20. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 1.5 s after click “Tray icon”">

21. 👁 watched, click “Main menu”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, click “Main menu”">

22. 👁 watched, 0.3 s after click “Main menu”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 0.3 s after click “Main menu”">

23. 👁 watched, 0.5 s after click “Main menu”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 0.5 s after click “Main menu”">

24. 👁 watched, 0.8 s after click “Main menu”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 0.8 s after click “Main menu”">

25. 👁 watched, 1.1 s after click “Main menu”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 1.1 s after click “Main menu”">

26. 👁 watched, 1.3 s after click “Main menu”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 1.3 s after click “Main menu”">

27. 👁 watched, click “Pause indexing”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, click “Pause indexing”">

28. before: press Enter on “Main menu”<br>
   <img src="step-28.png" width="320" alt="step 28: before: press Enter on “Main menu”">

29. 👁 watched, 0.6 s after press Enter on “Main menu”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 0.6 s after press Enter on “Main menu”">

30. 👁 watched, 1.1 s after press Enter on “Main menu”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 1.1 s after press Enter on “Main menu”">

31. 👁 watched, 1.6 s after press Enter on “Main menu”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 1.6 s after press Enter on “Main menu”">

32. 👁 watched, click “Main menu”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, click “Main menu”">

33. 👁 watched, 0.5 s after click “Main menu”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 0.5 s after click “Main menu”">

34. 👁 watched, 0.8 s after click “Main menu”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 0.8 s after click “Main menu”">

35. 👁 watched, 1.2 s after click “Main menu”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 1.2 s after click “Main menu”">

36. 👁 watched, 1.7 s after click “Main menu”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, 1.7 s after click “Main menu”">

37. 👁 watched, press ArrowDown on “Main menu”<br>
   <img src="step-37.png" width="320" alt="step 37: 👁 watched, press ArrowDown on “Main menu”">

38. 👁 watched, 0.6 s after press ArrowDown on “Main menu”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 0.6 s after press ArrowDown on “Main menu”">

39. 👁 watched, 1.1 s after press ArrowDown on “Main menu”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, 1.1 s after press ArrowDown on “Main menu”">

40. 👁 watched, 1.5 s after press ArrowDown on “Main menu”<br>
   <img src="step-40.png" width="320" alt="step 40: 👁 watched, 1.5 s after press ArrowDown on “Main menu”">

41. 👁 watched, click “Pause indexing”<br>
   <img src="step-41.png" width="320" alt="step 41: 👁 watched, click “Pause indexing”">

42. before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-42.png" width="320" alt="step 42: before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

43. before: type “Notes on the flat lease: we negotiated …” into “Contents”<br>
   <img src="step-43.png" width="320" alt="step 43: before: type “Notes on the flat lease: we negotiated …” into “Contents”">

44. before: click “Run tool”<br>
   <img src="step-44.png" width="320" alt="step 44: before: click “Run tool”">

45. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-45.png" width="320" alt="step 45: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

46. before: wait 1.5 s<br>
   <img src="step-46.png" width="320" alt="step 46: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="while paused, the paused banner takes the notice's place: the final screen">
