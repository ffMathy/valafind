# WhatGetsIndexed · build output next to a project file is skipped, a folder of the same name elsewhere is not

✅ **Holds.** Searching "blueberry pancakes recipe" lists "notes-k7q3.txt" under ~/Notes-k7q3/dist (0.81) and package.json under ~/Web-k7q3. "built-k7q3.txt" in ~/Web-k7q3/dist is not listed (2 results), and the footer reads "Up to date".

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

- typed “Web-k7q3/package.json” into “Path in the home folder, such as Docume…”
- typed “{"name": "web-k7q3", "version": "1.0.0"}” into “Contents”
- typed “Web-k7q3/dist/built-k7q3.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “Notes-k7q3/dist/notes-k7q3.txt” into “Path in the home folder, such as Docume…”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- ~/Web-k7q3/package.json with {"name": "web-k7q3", "version": "1.0.0"}
- ~/Web-k7q3/dist/built-k7q3.txt saying "a recipe for blueberry pancakes"
- ~/Notes-k7q3/dist/notes-k7q3.txt saying "a recipe for blueberry pancakes" (no project file in Notes-k7q3)

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Web-k7q3/package.json” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Web-k7q3/package.json” into “Path in the home folder, such as Docume…”">

3. after: type “{"name": "web-k7q3", "version": "1.0.0"}” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “{&quot;name&quot;: &quot;web-k7q3&quot;, &quot;version&quot;: &quot;1.0.0&quot;}” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Web-k7q3/dist/built-k7q3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Web-k7q3/dist/built-k7q3.txt” into “Path in the home folder, such as Docume…”">

6. after: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a recipe for blueberry pancakes” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Notes-k7q3/dist/notes-k7q3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Notes-k7q3/dist/notes-k7q3.txt” into “Path in the home folder, such as Docume…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1.5 s">

12. after: type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “blueberry pancakes recipe” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="build output next to a project file is skipped, a folder of the same name elsewhere is not: the final screen">
