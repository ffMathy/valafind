# WhatGetsIndexed · build output next to a project file is skipped, a folder of the same name elsewhere is not

✅ **Holds.** Searching "blueberry pancakes recipe" lists notes-k7q2.txt under ~/Notes-k7q2/dist (0.81) and package.json under ~/Web-k7q2; built-k7q2.txt from Web-k7q2/dist is not listed (2 results, index "Up to date").

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: build output next to a project file is skipped, a folder of the same name elsewhere is not
Given a folder "Web-<id>" holding "package.json", with the recipe in "Web-<id>/dist/built-<id>.txt"
And the recipe in "Notes-<id>/dist/notes-<id>.txt", a folder without a project file
When the user searches for it, until "notes-<id>.txt" is listed
Then "built-<id>.txt" is not listed
```

**Test data**

- typed “Web-k7q2/package.json” into “Path in the home folder, such as Docume…”
- typed “{"name": "web", "version": "1.0.0"}” into “Contents”
- typed “Web-k7q2/dist/built-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “Notes-k7q2/dist/notes-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- ~/Web-k7q2/package.json with {"name": "web", "version": "1.0.0"}
- ~/Web-k7q2/dist/built-k7q2.txt saying "a recipe for blueberry pancakes"
- ~/Notes-k7q2/dist/notes-k7q2.txt saying "a recipe for blueberry pancakes"

**Steps** (16)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Web-k7q2/package.json” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Web-k7q2/package.json” into “Path in the home folder, such as Docume…”">

2. before: type “{"name": "web", "version": "1.0.0"}” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “{&quot;name&quot;: &quot;web&quot;, &quot;version&quot;: &quot;1.0.0&quot;}” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Web-k7q2/dist/built-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Web-k7q2/dist/built-k7q2.txt” into “Path in the home folder, such as Docume…”">

5. before: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “a recipe for blueberry pancakes” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1 s">

8. before: type “Notes-k7q2/dist/notes-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Notes-k7q2/dist/notes-k7q2.txt” into “Path in the home folder, such as Docume…”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: wait 1 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1 s">

11. before: type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “blueberry pancakes recipe” into “Search files by meaning”">

12. before: wait 3 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 3 s">

13. 👁 watched, 1.5 s after wait 3 s<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.5 s after wait 3 s">

14. 👁 watched, 3 s after wait 3 s<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 3 s after wait 3 s">

15. 👁 watched, 4.6 s after wait 3 s<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 4.6 s after wait 3 s">

16. 👁 watched, 6 s after wait 3 s<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 6 s after wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="build output next to a project file is skipped, a folder of the same name elsewhere is not: the final screen">
