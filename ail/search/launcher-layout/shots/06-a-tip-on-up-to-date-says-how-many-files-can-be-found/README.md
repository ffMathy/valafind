# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** With the pointer resting on "Up to date", a tooltip shows "Index up to date · 1 files searchable" and under it the per-kind count "Documents 1", one file of the Documents kind.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes about the garden fence an…” into “Contents”
- typed “Documents/plan.txt” into “Path in the home folder, such as Docume…”
- typed “Plan for the spring: paint the shed, fi…” into “Contents”
- a text file ~/Documents/notes.txt (meeting notes about the garden fence), indexed as the one searchable document

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: hover over “Up to date”<br>
   <img src="step-01.png" width="320" alt="step 1: before: hover over “Up to date”">

2. before: hover over “Up to date”<br>
   <img src="step-02.png" width="320" alt="step 2: before: hover over “Up to date”">

3. 👁 watched, 0.5 s after hover over “Up to date”<br>
   <img src="step-03.png" width="320" alt="step 3: 👁 watched, 0.5 s after hover over “Up to date”">

4. 👁 watched, 1 s after hover over “Up to date”<br>
   <img src="step-04.png" width="320" alt="step 4: 👁 watched, 1 s after hover over “Up to date”">

5. 👁 watched, 1.5 s after hover over “Up to date”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1.5 s after hover over “Up to date”">

6. 👁 watched, 2 s after hover over “Up to date”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after hover over “Up to date”">

7. 👁 watched, 2.5 s after hover over “Up to date”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 2.5 s after hover over “Up to date”">

8. 👁 watched, type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

9. before: type “Meeting notes about the garden fence an…” into “Contents”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Meeting notes about the garden fence an…” into “Contents”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: type “Documents/plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Documents/plan.txt” into “Path in the home folder, such as Docume…”">

12. before: type “Plan for the spring: paint the shed, fi…” into “Contents”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “Plan for the spring: paint the shed, fi…” into “Contents”">

**The screen it ended on**

<img src="final.png" width="480" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
