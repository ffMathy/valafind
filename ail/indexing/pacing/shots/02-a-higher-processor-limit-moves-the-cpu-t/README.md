# Pacing · a higher processor limit moves the CPU target

❌ **Does not hold.** not decided after 30 actions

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

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as on its first start” into “How it starts: as normal, without the m…”

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: click “Main menu”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Main menu”">

5. after: click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tray icon”">

6. after: click “Preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Preferences”">

7. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press ArrowRight on “Maximum CPU percent”">

8. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press ArrowRight on “Maximum CPU percent”">

9. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press ArrowRight on “Maximum CPU percent”">

10. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press ArrowRight on “Maximum CPU percent”">

11. after: click “Save”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Save”">

12. after: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press ArrowLeft on “Maximum CPU percent”">

13. after: click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tray icon”">

14. after: click “Index status and preferences”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Index status and preferences”">

15. after: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press ArrowLeft on “Maximum CPU percent”">

16. after: click “Save”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Save”">

17. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press ArrowRight on “Maximum CPU percent”">

18. after: click “Tray icon”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tray icon”">

19. after: click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tray icon”">

20. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

21. after: type “as on its first start” into “How it starts: as normal, without the m…”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “as on its first start” into “How it starts: as normal, without the m…”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a higher processor limit moves the CPU target: the final screen">
