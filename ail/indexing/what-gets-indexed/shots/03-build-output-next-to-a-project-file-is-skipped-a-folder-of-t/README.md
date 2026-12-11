# WhatGetsIndexed · build output next to a project file is skipped, a folder of the same name elsewhere is not

✅ **Holds.** Searching "blueberry pancakes recipe" lists "notes-k7q2.txt" under ~/Notes-k7q2/dist (0.81) and package.json from ~/Web-k7q2, 2 results in all; "built-k7q2.txt" from ~/Web-k7q2/dist is not listed, and the footer reads "Up to date".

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
- typed “{"name": "web-k7q2", "version": "1.0.0"}” into “Contents”
- typed “Web-k7q2/dist/built-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “Notes-k7q2/dist/notes-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- ~/Web-k7q2/package.json with {"name": "web-k7q2", "version": "1.0.0"}
- ~/Web-k7q2/dist/built-k7q2.txt saying "a recipe for blueberry pancakes"
- ~/Notes-k7q2/dist/notes-k7q2.txt saying "a recipe for blueberry pancakes" (no project file in Notes-k7q2)

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Web-k7q2/package.json” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Web-k7q2/package.json” into “Path in the home folder, such as Docume…”">

2. before: type “{"name": "web-k7q2", "version": "1.0.0"}” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “{&quot;name&quot;: &quot;web-k7q2&quot;, &quot;version&quot;: &quot;1.0.0&quot;}” into “Contents”">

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

12. before: wait 2 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="build output next to a project file is skipped, a folder of the same name elsewhere is not: the final screen">
