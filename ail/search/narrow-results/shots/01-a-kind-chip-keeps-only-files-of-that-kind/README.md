# NarrowResults · a kind chip keeps only files of that kind

✅ **Holds.** After searching "pears" and clicking "Code", "Code" was chosen and only pears.py was listed (1 result); pears.txt was gone. After clicking "All", "All" is chosen and both pears.txt (0.83) and pears.py (0.82) are listed again, with the heading row reading "2 results · 2 ms".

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
- typed “Notes about pears: ripe pears from the …” into “Contents”
- typed “Documents/pears.py” into “Path in the home folder, such as Docume…”
- typed “# pears.py: count ripe pears in the orc…” into “Contents”
- typed “pears” into “Search files by meaning”
- ~/Documents/pears.txt, a note: "Notes about pears: ripe pears from the orchard, how to store pears and bake a pear tart."
- ~/Documents/pears.py, a Python script that counts ripe pears in the orchard

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes about pears: ripe pears from the …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes about pears: ripe pears from the …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/pears.py” into “Path in the home folder, such as Docume…”">

5. before: type “# pears.py: count ripe pears in the orc…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “# pears.py: count ripe pears in the orc…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1.5 s">

9. before: click “Code”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Code”">

10. before: wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1.5 s">

11. before: wait 1.5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a kind chip keeps only files of that kind: the final screen">
