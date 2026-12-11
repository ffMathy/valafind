# NarrowResults · the filters are kept until the user changes them

✅ **Holds.** I reopened the launcher with Ctrl+Alt+Space and searched "pears" again. The "Code" chip is still shaded as chosen, and the heading row reads "1 result · 9 ms". The only file listed is pears.py; pears.txt is not shown.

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
- typed “# Sort the pears from the orchard by ri…” into “Contents”
- typed “Documents/pears.txt” into “Path in the home folder, such as Docume…”
- typed “Note to self: the pears in the orchard …” into “Contents”
- typed “pears” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- ~/Documents/pears.py, a Python script about sorting pears
- ~/Documents/pears.txt, a text note about the pears in the orchard

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”">

3. after: type “# Sort the pears from the orchard by ri…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “# Sort the pears from the orchard by ri…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Note to self: the pears in the orchard …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Note to self: the pears in the orchard …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “pears” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “pears” into “Search files by meaning”">

10. 👁 watched, 1.1 s after click “Code”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Code”">

11. 👁 watched, 2.1 s after click “Code”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Code”">

12. 👁 watched, 3.1 s after click “Code”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.1 s after click “Code”">

13. after: click “Code”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Code”">

14. after: click “Close”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Close”">

15. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

**The screen it ended on**, after: type “pears” into “Search files by meaning”

<img src="final.png" width="512" alt="the filters are kept until the user changes them: the final screen">
