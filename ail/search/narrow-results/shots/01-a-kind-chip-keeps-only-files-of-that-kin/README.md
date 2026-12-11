# NarrowResults · a kind chip keeps only files of that kind

✅ **Holds.** After clicking "Code", the Code chip was shaded and only pears.py was listed (1 result); pears.txt was gone. After clicking "All", the All chip is shaded, the heading reads "2 results · 1 ms", and both pears.txt (~/Documents) and pears.py (~/Code) are listed again.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a kind chip keeps only files of that kind
Given a note "pears.txt" and a script "pears.py", both about pears
When the user searches for "pears" and clicks "Code"
Then "Code" is chosen, and "pears.py" is listed but "pears.txt" is not
When the user clicks "All"
Then both are listed again
```

**Test data**

- typed “Documents/pears.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about pears: ripe pears are sweet…” into “Contents”
- typed “Code/pears.py” into “Path in the home folder, such as Docume…”
- typed “# Script about pears: sort ripe pears b…” into “Contents”
- typed “pears” into “Search files by meaning”
- a note ~/Documents/pears.txt: "Notes about pears: ripe pears are sweet and juicy, best picked in late summer."
- a script ~/Code/pears.py about sorting ripe pears by sweetness

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes about pears: ripe pears are sweet…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes about pears: ripe pears are sweet…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Code/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Code/pears.py” into “Path in the home folder, such as Docume…”">

6. after: type “# Script about pears: sort ripe pears b…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# Script about pears: sort ripe pears b…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1.5 s">

10. after: click “Code”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Code”">

11. after: click “All”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “All”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="a kind chip keeps only files of that kind: the final screen">
