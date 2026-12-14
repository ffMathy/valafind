# NarrowResults · a kind chip keeps only files of that kind

✅ **Holds.** After searching "pears" and clicking "Code", "Code" was chosen and only pears.py was listed, not pears.txt. After clicking "All", the list shows both pears.txt and pears.py again ("2 results · 1 ms"), with "All" chosen.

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
- typed “Notes on pears: the Conference pears in…” into “Contents”
- typed “Documents/pears.py” into “Path in the home folder, such as Docume…”
- typed “# pears.py: sort the pear harvest by ri…” into “Contents”
- typed “pears” into “Search files by meaning”
- ~/Documents/pears.txt, a note about Conference pears ripening in the orchard
- ~/Documents/pears.py, a Python script sorting the pear harvest by ripeness

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on pears: the Conference pears in…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on pears: the Conference pears in…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”">

6. after: type “# pears.py: sort the pear harvest by ri…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# pears.py: sort the pear harvest by ri…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “pears” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “pears” into “Search files by meaning”">

9. after: click “Code”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Code”">

10. after: click “All”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “All”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="a kind chip keeps only files of that kind: the final screen">
