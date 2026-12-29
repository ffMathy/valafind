# LauncherLayout · a tip on "Up to date" says how many files can be found

✅ **Holds.** With the pointer resting on "Up to date", a tip reads "Index up to date · 3 files searchable" and under it "Documents 2 · Code 1", matching the two text files and one Python file saved.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on "Up to date" says how many files can be found
When the user rests the pointer on "Up to date"
Then a tip reads "Index up to date · … files searchable", and under it the files of each kind, such as "Documents 2 · Code 1"
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “This lease covers the flat on Mill Road…” into “Contents”
- typed “Documents/garden.txt” into “Path in the home folder, such as Docume…”
- typed “Plant the tomatoes in May and water the…” into “Contents”
- typed “Documents/hello.py” into “Path in the home folder, such as Docume…”
- typed “def greet(name): return 'Hello, ' + name” into “Contents”
- Documents/lease.txt, a text file about the lease of a flat on Mill Road
- Documents/garden.txt, a text file about planting tomatoes
- Documents/hello.py, a one-line Python function

**Steps** (28)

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

9. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

10. after: type “This lease covers the flat on Mill Road…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “This lease covers the flat on Mill Road…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

13. after: type “Plant the tomatoes in May and water the…” into “Contents”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Plant the tomatoes in May and water the…” into “Contents”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Documents/hello.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Documents/hello.py” into “Path in the home folder, such as Docume…”">

16. after: type “def greet(name): return 'Hello, ' + name” into “Contents”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “def greet(name): return 'Hello, ' + name” into “Contents”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: wait 5 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 5 s">

19. 👁 watched, 0.5 s after hover over “Search your files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after hover over “Search your files by meaning”">

20. 👁 watched, 1 s after hover over “Search your files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after hover over “Search your files by meaning”">

21. 👁 watched, 1.5 s after hover over “Search your files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after hover over “Search your files by meaning”">

22. after: hover over “Search your files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: hover over “Search your files by meaning”">

23. 👁 watched, 0.5 s after hover over “Up to date”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after hover over “Up to date”">

24. 👁 watched, 1 s after hover over “Up to date”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after hover over “Up to date”">

25. 👁 watched, 1.5 s after hover over “Up to date”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after hover over “Up to date”">

26. 👁 watched, 2 s after hover over “Up to date”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after hover over “Up to date”">

27. 👁 watched, 2.5 s after hover over “Up to date”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.5 s after hover over “Up to date”">

28. 👁 watched, 3 s after hover over “Up to date”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after hover over “Up to date”">

**The screen it ended on**, after: hover over “Up to date”

<img src="final.png" width="512" alt="a tip on &quot;Up to date&quot; says how many files can be found: the final screen">
