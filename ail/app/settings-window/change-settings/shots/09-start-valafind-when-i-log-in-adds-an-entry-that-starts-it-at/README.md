# ChangeSettings · Start Valafind when I log in adds an entry that starts it at sign-in

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Start Valafind when I log in adds an entry that starts it at sign-in
When the user turns on "Start Valafind when I log in" and clicks "Save"
Then the desktop's autostart folder holds a Valafind entry that starts it in the background
When the user turns it off and clicks "Save"
Then the entry is gone
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.config/autostart” into “Path in the home folder, such as .confi…”

**Steps** (26)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: click “Tray icon”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Tray icon”">

3. before: click “Page down”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Page down”">

4. before: click “Page down”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Page down”">

5. before: click “Page down”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Page down”">

6. before: click “Page down”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Page down”">

7. before: click “Line down”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Line down”">

8. before: click “Start Valafind when I log in”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Start Valafind when I log in”">

9. before: click “Start Valafind when I log in”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Start Valafind when I log in”">

10. before: click “Save”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Save”">

11. before: click “Start Valafind when I log in”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Start Valafind when I log in”">

12. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-12.png" width="320" alt="step 12: before: choose “List the home folder” in “Tool to run”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

15. before: click “Tray icon”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Tray icon”">

16. before: wait 1 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 1 s">

17. before: wait 1.5 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 1.5 s">

18. before: click “Page down”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Page down”">

19. before: click “Page down”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Page down”">

20. before: click “Start Valafind when I log in”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Start Valafind when I log in”">

21. before: click “Save”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Save”">

22. before: click “Start Valafind when I log in”<br>
   <img src="step-22.png" width="320" alt="step 22: before: click “Start Valafind when I log in”">

23. before: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-23.png" width="320" alt="step 23: before: choose “Show a file of the home folder” in “Tool to run”">

24. before: type “.config/autostart” into “Path in the home folder, such as .confi…”<br>
   <img src="step-24.png" width="320" alt="step 24: before: type “.config/autostart” into “Path in the home folder, such as .confi…”">

25. before: click “Run tool”<br>
   <img src="step-25.png" width="320" alt="step 25: before: click “Run tool”">

26. before: wait 1.5 s<br>
   <img src="step-26.png" width="320" alt="step 26: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Start Valafind when I log in adds an entry that starts it at sign-in: the final screen">
