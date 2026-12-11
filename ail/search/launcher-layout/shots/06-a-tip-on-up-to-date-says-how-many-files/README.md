# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** Resting the pointer on "Up to date" in the footer shows a tip reading "Index up to date · 1 files searchable", with "Documents 1" under it, giving the count of each kind of file.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the lease: we negotiated the d…” into “Contents”
- typed “Documents/budget-notes.txt” into “Path in the home folder, such as Docume…”
- a text file ~/Documents/lease-notes.txt about negotiating the lease deposit, saved so the index has one document

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: hover over “Up to date”<br>
   <img src="step-02.png" width="512" alt="step 2: after: hover over “Up to date”">

3. after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Notes on the lease: we negotiated the d…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Notes on the lease: we negotiated the d…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

**The screen it ended on**, after: type “Documents/budget-notes.txt” into “Path in the home folder, such as Docume…”

<img src="final.png" width="512" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
