# NarrowResults · a kind chip keeps only files of that kind

✅ **Holds.** With "Code" chosen, the list showed only "pears.py" and not "pears.txt". After clicking "All", which is now highlighted, the list shows both pears.txt and pears.py again, and the heading reads "2 results · 1 ms".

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
- typed “Notes about pears: ripe pears are soft …” into “Contents”
- typed “Documents/pears.py” into “Path in the home folder, such as Docume…”
- typed “# Sort pears by ripeness
def ripe_pears…” into “Contents”
- typed “pears” into “Search files by meaning”
- ~/Documents/pears.txt: a note about pears (ripe pears soft near the stem, Conference pears keep in a cellar)
- ~/Documents/pears.py: a Python script that sorts pears by ripeness

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes about pears: ripe pears are soft …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes about pears: ripe pears are soft …” into “Contents”">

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

8. after: type “pears” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “pears” into “Search files by meaning”">

9. after: click “Code”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Code”">

**The screen it ended on**, after: click “All”

<img src="final.png" width="512" alt="a kind chip keeps only files of that kind: the final screen">
