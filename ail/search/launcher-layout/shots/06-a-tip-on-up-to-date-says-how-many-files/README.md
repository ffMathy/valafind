# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** With the pointer resting on "Up to date" in the footer, a tip reads "Index up to date · 3 files searchable" and under it "Documents 2 · Code 1", matching the two text files and one Python file that were indexed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes about the garden project …” into “Contents”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The lease agreement for the flat, where…” into “Contents”
- typed “Documents/hello.py” into “Path in the home folder, such as Docume…”
- typed “def hello(name): print('Hello, ' + name)” into “Contents”
- Documents/notes.txt, a text file with meeting notes about the garden project
- Documents/lease.txt, a text file about the lease agreement for the flat
- Documents/hello.py, a Python code file with a hello function

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 0.6 s after hover over “Up to date”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 0.6 s after hover over “Up to date”">

3. 👁 watched, 1 s after hover over “Up to date”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1 s after hover over “Up to date”">

4. 👁 watched, 1.5 s after hover over “Up to date”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.5 s after hover over “Up to date”">

5. 👁 watched, 2 s after hover over “Up to date”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after hover over “Up to date”">

6. 👁 watched, 2.5 s after hover over “Up to date”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.5 s after hover over “Up to date”">

7. 👁 watched, type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

8. after: hover over “Up to date”<br>
   <img src="step-08.png" width="512" alt="step 8: after: hover over “Up to date”">

9. after: type “Meeting notes about the garden project …” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Meeting notes about the garden project …” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

12. after: type “The lease agreement for the flat, where…” into “Contents”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “The lease agreement for the flat, where…” into “Contents”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “Documents/hello.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Documents/hello.py” into “Path in the home folder, such as Docume…”">

15. after: type “def hello(name): print('Hello, ' + name)” into “Contents”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “def hello(name): print('Hello, ' + name)” into “Contents”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. 👁 watched, 1 s after hover over “Best matches by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after hover over “Best matches by meaning”">

18. 👁 watched, 2 s after hover over “Best matches by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after hover over “Best matches by meaning”">

19. 👁 watched, 3 s after hover over “Best matches by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3 s after hover over “Best matches by meaning”">

20. 👁 watched, 4 s after hover over “Best matches by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 4 s after hover over “Best matches by meaning”">

21. 👁 watched, hover over “Up to date”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, hover over “Up to date”">

22. 👁 watched, 0.5 s after hover over “Up to date”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.5 s after hover over “Up to date”">

23. 👁 watched, 1 s after hover over “Up to date”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1 s after hover over “Up to date”">

24. 👁 watched, 1.5 s after hover over “Up to date”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.5 s after hover over “Up to date”">

25. 👁 watched, 2 s after hover over “Up to date”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2 s after hover over “Up to date”">

26. 👁 watched, 2.5 s after hover over “Up to date”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.5 s after hover over “Up to date”">

27. 👁 watched, 3 s after hover over “Up to date”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3 s after hover over “Up to date”">

**The screen it ended on**, after: hover over “Best matches by meaning”

<img src="final.png" width="512" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
