# NarrowResults · the filters are kept until the user changes them

✅ **Holds.** After closing with "Code" chosen, reopening with Ctrl+Alt+Space and searching "pears" again, the "Code" chip is still highlighted (filled blue). The list shows "1 result" with only pears.py (PY); pears.txt is not listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the filters are kept until the user changes them
Given the user chose "Code" and closed the launcher
When the user opens it with Ctrl+Alt+Space and searches again
Then "Code" is still chosen and only code is listed
```

**Test data**

- typed “Documents/pears.py” into “Path in the home folder, such as Docume…”
- typed “def ripe_pears(pears):
    # pick the p…” into “Contents”
- typed “Documents/pears.txt” into “Path in the home folder, such as Docume…”
- typed “Shopping note: buy ripe pears at the ma…” into “Contents”
- typed “pears” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- ~/Documents/pears.py, a Python script about picking ripe pears
- ~/Documents/pears.txt, a shopping note about buying ripe pears

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”">

3. after: type “def ripe_pears(pears):
    # pick the p…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “def ripe_pears(pears):
    # pick the p…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Shopping note: buy ripe pears at the ma…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Shopping note: buy ripe pears at the ma…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “pears” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “pears” into “Search files by meaning”">

9. after: click “Code”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Code”">

10. after: click “Close”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Close”">

11. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

**The screen it ended on**, after: type “pears” into “Search files by meaning”

<img src="final.png" width="512" alt="the filters are kept until the user changes them: the final screen">
