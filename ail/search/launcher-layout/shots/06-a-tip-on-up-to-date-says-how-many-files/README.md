# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** Resting the pointer on "Up to date" shows a tip reading "Index up to date · 1 files searchable", and under it the files of each kind, "Documents 1".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”
- typed “Garden plan: tomatoes along the south f…” into “Contents”
- typed “Code/hello.py” into “Path in the home folder, such as Docume…”
- a text file ~/Documents/garden-plan.txt (a garden plan), indexed so the tip has a kind to count

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 0.6 s after hover over “Up to date”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 0.6 s after hover over “Up to date”">

3. 👁 watched, 1 s after hover over “Up to date”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1 s after hover over “Up to date”">

4. 👁 watched, 1.6 s after hover over “Up to date”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.6 s after hover over “Up to date”">

5. 👁 watched, 2.1 s after hover over “Up to date”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after hover over “Up to date”">

6. 👁 watched, 2.6 s after hover over “Up to date”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.6 s after hover over “Up to date”">

7. 👁 watched, 3.1 s after hover over “Up to date”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after hover over “Up to date”">

8. after: hover over “Up to date”<br>
   <img src="step-08.png" width="512" alt="step 8: after: hover over “Up to date”">

9. after: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Garden plan: tomatoes along the south f…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Garden plan: tomatoes along the south f…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

**The screen it ended on**, after: type “Code/hello.py” into “Path in the home folder, such as Docume…”

<img src="final.png" width="512" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
