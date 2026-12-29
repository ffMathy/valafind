# NarrowResults · the filters are kept until the user changes them

✅ **Holds.** After choosing "Code", closing the launcher and reopening it with Ctrl+Alt+Space, a new search for "ripe pears" shows the "Code" chip still highlighted and "1 result": only pears.py is listed, and pears.txt (also about pears, listed under All before) is not.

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
- typed “Pears are sweet fruit. These notes are …” into “Contents”
- typed “Documents/pears.py” into “Path in the home folder, such as Docume…”
- typed “def count_ripe_pears(pears):
    """Cou…” into “Contents”
- typed “pears” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “ripe pears” into “Search files by meaning”
- a note Documents/pears.txt about pears
- a Python script Documents/pears.py about counting ripe pears

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Pears are sweet fruit. These notes are …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pears are sweet fruit. These notes are …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 2 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 2 s">

6. after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”">

7. after: type “def count_ripe_pears(pears):
    """Cou…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “def count_ripe_pears(pears):
    &quot;&quot;&quot;Cou…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “pears” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “pears” into “Search files by meaning”">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. after: click “Code”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Code”">

12. after: click “Close”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Close”">

13. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

**The screen it ended on**, after: type “ripe pears” into “Search files by meaning”

<img src="final.png" width="512" alt="the filters are kept until the user changes them: the final screen">
