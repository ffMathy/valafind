# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** With the pointer on "✓ Up to date" in the footer, a tip reads "Index up to date · 1 files searchable" with "Documents 1" on the line under it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/garden-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Garden notes: plant tomatoes in May, wa…” into “Contents”
- typed “Projects/hello.py” into “Path in the home folder, such as Docume…”
- typed “def hello():
    print('Hello, world')
…” into “Contents”
- a text file ~/Documents/garden-notes.txt with a few lines of garden notes

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 0.6 s after hover over “Up to date”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 0.6 s after hover over “Up to date”">

3. 👁 watched, 1.1 s after hover over “Up to date”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1.1 s after hover over “Up to date”">

4. 👁 watched, 1.6 s after hover over “Up to date”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.6 s after hover over “Up to date”">

5. 👁 watched, type “Documents/garden-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, type “Documents/garden-notes.txt” into “Path in the home folder, such as Docume…”">

6. after: hover over “Up to date”<br>
   <img src="step-06.png" width="512" alt="step 6: after: hover over “Up to date”">

7. after: type “Garden notes: plant tomatoes in May, wa…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Garden notes: plant tomatoes in May, wa…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Projects/hello.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Projects/hello.py” into “Path in the home folder, such as Docume…”">

**The screen it ended on**, after: type “def hello():
    print('Hello, world')
…” into “Contents”

<img src="final.png" width="512" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
