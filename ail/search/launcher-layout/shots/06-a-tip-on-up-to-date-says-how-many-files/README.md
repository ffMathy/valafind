# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** With the pointer resting on "Up to date" in the footer, a tip reads "Index up to date · 3 files searchable" and, on the line under it, "Documents 2 · Code 1", matching the two text files and one Python file saved.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes about the garden party an…” into “Contents”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the apartment, with…” into “Contents”
- typed “Documents/hello.py” into “Path in the home folder, such as Docume…”
- typed “def greet(name): print('Hello, ' + name)” into “Contents”
- Documents/notes.txt: a text file with meeting notes about the garden party
- Documents/lease.txt: a text file with a lease agreement for the apartment
- Documents/hello.py: a one-line Python file, def greet(name): print('Hello, ' + name)

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 0.5 s after hover over “Up to date”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 0.5 s after hover over “Up to date”">

3. 👁 watched, 1 s after hover over “Up to date”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1 s after hover over “Up to date”">

4. 👁 watched, 1.5 s after hover over “Up to date”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.5 s after hover over “Up to date”">

5. 👁 watched, 2 s after hover over “Up to date”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after hover over “Up to date”">

6. 👁 watched, 2.5 s after hover over “Up to date”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.5 s after hover over “Up to date”">

7. 👁 watched, 3 s after hover over “Up to date”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after hover over “Up to date”">

8. after: hover over “Up to date”<br>
   <img src="step-08.png" width="512" alt="step 8: after: hover over “Up to date”">

9. after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Meeting notes about the garden party an…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Meeting notes about the garden party an…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

13. after: type “Lease agreement for the apartment, with…” into “Contents”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Lease agreement for the apartment, with…” into “Contents”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Documents/hello.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Documents/hello.py” into “Path in the home folder, such as Docume…”">

16. after: type “def greet(name): print('Hello, ' + name)” into “Contents”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “def greet(name): print('Hello, ' + name)” into “Contents”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

**The screen it ended on**, after: wait 5 s

<img src="final.png" width="512" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
