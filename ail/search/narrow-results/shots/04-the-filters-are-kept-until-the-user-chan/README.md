# NarrowResults · the filters are kept until the user changes them

✅ **Holds.** After closing the launcher, reopening it with Ctrl+Alt+Space and searching "pears" again, the "Code" chip is still the one shaded blue. The list shows "1 result · 4 ms" with only pears.py; pears.txt is not listed.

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
- typed “A note about pears: ripe pears, pear tr…” into “Contents”
- typed “Documents/pears.py” into “Path in the home folder, such as Docume…”
- typed “# Sort pears by ripeness
def ripe_pears…” into “Contents”
- typed “pears” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- a note ~/Documents/pears.txt about pears
- a Python script ~/Documents/pears.py that sorts pears by ripeness

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A note about pears: ripe pears, pear tr…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A note about pears: ripe pears, pear tr…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”">

6. after: type “# Sort pears by ripeness
def ripe_pears…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# Sort pears by ripeness
def ripe_pears…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “pears” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “pears” into “Search files by meaning”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: click “Code”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Code”">

12. after: wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1.5 s">

13. after: wait 1 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1 s">

14. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 1.5 s">

**The screen it ended on**, after: type “pears” into “Search files by meaning”

<img src="final.png" width="512" alt="the filters are kept until the user changes them: the final screen">
