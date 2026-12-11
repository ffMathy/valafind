# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** Resting the pointer on "Up to date" in the footer shows a tip reading "Index up to date · 1 files searchable", with "Documents 1" on the line under it, listing the searchable files by kind as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes about the garden fence re…” into “Contents”
- typed “Projects/app.py” into “Path in the home folder, such as Docume…”
- typed “def main():
    print('hello from the w…” into “Contents”
- a text file ~/Documents/notes.txt with meeting notes, indexed as one document

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 0.6 s after hover over “Up to date”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 0.6 s after hover over “Up to date”">

3. 👁 watched, 1.1 s after hover over “Up to date”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1.1 s after hover over “Up to date”">

4. 👁 watched, 1.6 s after hover over “Up to date”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.6 s after hover over “Up to date”">

5. 👁 watched, 2 s after hover over “Up to date”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after hover over “Up to date”">

6. 👁 watched, type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

7. after: hover over “Up to date”<br>
   <img src="step-07.png" width="512" alt="step 7: after: hover over “Up to date”">

8. after: type “Meeting notes about the garden fence re…” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Meeting notes about the garden fence re…” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Projects/app.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Projects/app.py” into “Path in the home folder, such as Docume…”">

**The screen it ended on**, after: type “def main():
    print('hello from the w…” into “Contents”

<img src="final.png" width="512" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
