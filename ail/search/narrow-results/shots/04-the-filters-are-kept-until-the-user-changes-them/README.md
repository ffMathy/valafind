# NarrowResults · the filters are kept until the user changes them

✅ **Holds.** After closing the launcher and reopening it with Ctrl+Alt+Space, searching "pears" again shows the "Code" chip still highlighted as chosen. The list holds only pears.py (~/Code, PY), and the heading reads "1 result · 3 ms". pears.txt is not listed, so only code is listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the filters are kept until the user changes them
Given the user chose "Code" and closed the launcher
When the user opens it with Ctrl+Alt+Space and searches again
Then "Code" is still chosen and only code is listed
```

**Test data**

- typed “Documents/pears.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about pears: ripe pears are sweet…” into “Contents”
- typed “Code/pears.py” into “Path in the home folder, such as Docume…”
- typed “# pick ripe pears
def pick_pears(trees)…” into “Contents”
- typed “pears” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- a note Documents/pears.txt about ripe pears
- a script Code/pears.py with a pick_pears function

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes about pears: ripe pears are sweet…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes about pears: ripe pears are sweet…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Code/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Code/pears.py” into “Path in the home folder, such as Docume…”">

5. before: type “# pick ripe pears
def pick_pears(trees)…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “# pick ripe pears
def pick_pears(trees)…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “pears” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “pears” into “Search files by meaning”">

8. before: wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1.5 s">

9. before: click “Code”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Code”">

10. before: wait 1 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1 s">

11. before: wait 1 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1 s">

12. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

13. before: click “Tap”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Tap”">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

15. before: type “pears” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “pears” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="the filters are kept until the user changes them: the final screen">
