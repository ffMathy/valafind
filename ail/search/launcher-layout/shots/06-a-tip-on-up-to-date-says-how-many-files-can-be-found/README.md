# LauncherLayout · a tip on "Up to date" says how many files can be found

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “alt+F7” into “Keys to hold, such as ctrl+v”
- typed “alt+F8” into “Keys to hold, such as ctrl+v”
- typed “alt+F10” into “Keys to hold, such as ctrl+v”
- typed “Up” into “Keys to hold, such as ctrl+v”
- typed “Return” into “Keys to hold, such as ctrl+v”

**Steps** (23)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: hover over “Up to date”<br>
   <img src="step-01.png" width="320" alt="step 1: before: hover over “Up to date”">

2. before: make the window 1400 × 1000<br>
   <img src="step-02.png" width="320" alt="step 2: before: make the window 1400 × 1000">

3. before: type “alt+F7” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “alt+F7” into “Keys to hold, such as ctrl+v”">

4. before: click “Tap”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Tap”">

5. before: press ArrowUp on “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: press ArrowUp on “Search files by meaning”">

6. before: press ArrowUp on “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: press ArrowUp on “Search files by meaning”">

7. before: press Enter on “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: press Enter on “Search files by meaning”">

8. before: type “alt+F8” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “alt+F8” into “Keys to hold, such as ctrl+v”">

9. before: click “Tap”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Tap”">

10. before: press ArrowUp on “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: press ArrowUp on “Search files by meaning”">

11. before: press ArrowUp on “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: before: press ArrowUp on “Search files by meaning”">

12. before: click “Tap”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Tap”">

13. before: press ArrowUp on “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: before: press ArrowUp on “Search files by meaning”">

14. before: press Enter on “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: before: press Enter on “Search files by meaning”">

15. before: type “alt+F10” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “alt+F10” into “Keys to hold, such as ctrl+v”">

16. before: click “Tap”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Tap”">

17. before: click “Tap”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Tap”">

18. before: type “alt+F7” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “alt+F7” into “Keys to hold, such as ctrl+v”">

19. before: click “Tap”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Tap”">

20. before: type “Up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “Up” into “Keys to hold, such as ctrl+v”">

21. before: click “Tap”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Tap”">

22. before: click “Tap”<br>
   <img src="step-22.png" width="320" alt="step 22: before: click “Tap”">

23. before: type “Return” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="320" alt="step 23: before: type “Return” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**

<img src="final.png" width="480" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
