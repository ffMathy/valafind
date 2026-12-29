# NarrowResults · a kind chip keeps only files of that kind

✅ **Holds.** After searching "pears" and clicking "Code", the Code chip was highlighted and only pears.py was listed (1 result), with pears.txt absent. After clicking "All", the All chip is highlighted and both pears.txt and pears.py are listed again ("2 results").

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
- typed “Pears are sweet fruit. Ripe pears from …” into “Contents”
- typed “Documents/pears.py” into “Path in the home folder, such as Docume…”
- typed “# Pears: count the ripe pears picked in…” into “Contents”
- typed “pears” into “Search files by meaning”
- a note ~/Documents/pears.txt: "Pears are sweet fruit. Ripe pears from the orchard are picked in autumn."
- a Python script ~/Documents/pears.py that counts the ripe pears picked in the orchard

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Pears are sweet fruit. Ripe pears from …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pears are sweet fruit. Ripe pears from …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/pears.py” into “Path in the home folder, such as Docume…”">

6. after: type “# Pears: count the ripe pears picked in…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “# Pears: count the ripe pears picked in…” into “Contents”">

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
