# Pacing · a higher processor limit moves the CPU target

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a higher processor limit moves the CPU target
Given indexing is under way
When the user opens Settings, moves "Maximum CPU" to 50 % and presses Save
And points at the CPU meter in the launcher's index panel
Then a tooltip reads "Target 45%"
```

**Test data**

- typed “Documents/pacing-cpu-1.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on pacing: the orchard harvest sc…” into “Contents”
- typed “Documents/pacing-cpu-2.txt” into “Path in the home folder, such as Docume…”
- typed “50” into “Maximum CPU percent”
- typed “Documents/pacing-cpu-3.txt” into “Path in the home folder, such as Docume…”
- typed “Documents/pacing-cpu-4.txt” into “Path in the home folder, such as Docume…”

**Steps** (29)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/pacing-cpu-1.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/pacing-cpu-1.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on pacing: the orchard harvest sc…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on pacing: the orchard harvest sc…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/pacing-cpu-2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/pacing-cpu-2.txt” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: click “Index status and preferences”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Index status and preferences”">

7. before: click “Main menu”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Main menu”">

8. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-08.png" width="320" alt="step 8: before: press ArrowRight on “Maximum CPU percent”">

9. before: type “50” into “Maximum CPU percent”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “50” into “Maximum CPU percent”">

10. before: scroll to “Maximum GPU percent”<br>
   <img src="step-10.png" width="320" alt="step 10: before: scroll to “Maximum GPU percent”">

11. before: wait 1 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1 s">

12. before: click “Tray icon”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Tray icon”">

13. before: wait 1.5 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 1.5 s">

14. before: type “Documents/pacing-cpu-3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “Documents/pacing-cpu-3.txt” into “Path in the home folder, such as Docume…”">

15. before: click “Run tool”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Run tool”">

16. before: click “Index status and preferences”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Index status and preferences”">

17. before: hover over “CPU”<br>
   <img src="step-17.png" width="320" alt="step 17: before: hover over “CPU”">

18. before: click “Tray icon”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Tray icon”">

19. before: wait 1.5 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1.5 s">

20. before: type “Documents/pacing-cpu-4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “Documents/pacing-cpu-4.txt” into “Path in the home folder, such as Docume…”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 1 s after click “Run tool”">

23. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 2 s after click “Run tool”">

24. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 3.1 s after click “Run tool”">

25. 👁 watched, hover over “77%”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, hover over “77%”">

26. before: hover over “CPU”<br>
   <img src="step-26.png" width="320" alt="step 26: before: hover over “CPU”">

27. 👁 watched, 0.6 s after hover over “CPU”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 0.6 s after hover over “CPU”">

28. 👁 watched, 1.1 s after hover over “CPU”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 1.1 s after hover over “CPU”">

29. 👁 watched, 1.6 s after hover over “CPU”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 1.6 s after hover over “CPU”">

**The screen it ended on**

<img src="final.png" width="480" alt="a higher processor limit moves the CPU target: the final screen">
