# WhatGetsIndexed · build output next to a project file is skipped, a folder of the same name elsewhere is not

✅ **Holds.** Searching for "blueberry pancakes recipe" lists "notes-k7q2.txt" under "~/Notes-k7q2/dist" and, of the Web-k7q2 folder, only "package.json"; the launcher says "2 results" and the footer "Up to date", and "built-k7q2.txt" is not listed although it was saved earlier with the same recipe.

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
- ~/Web-k7q2/package.json, a project file with name and version
- ~/Web-k7q2/dist/built-k7q2.txt saying "a recipe for blueberry pancakes"
- ~/Notes-k7q2/dist/notes-k7q2.txt saying "a recipe for blueberry pancakes", in a folder without a project file

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Web-k7q2/package.json” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Web-k7q2/package.json” into “Path in the home folder, such as Docume…”">

3. after: type “{"name": "web-k7q2", "version": "1.0.0"}” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “{&quot;name&quot;: &quot;web-k7q2&quot;, &quot;version&quot;: &quot;1.0.0&quot;}” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Web-k7q2/dist/built-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Web-k7q2/dist/built-k7q2.txt” into “Path in the home folder, such as Docume…”">

6. after: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a recipe for blueberry pancakes” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Notes-k7q2/dist/notes-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Notes-k7q2/dist/notes-k7q2.txt” into “Path in the home folder, such as Docume…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “blueberry pancakes recipe” into “Search files by meaning”">

**The screen it ended on**, after: wait 5 s

<img src="final.png" width="512" alt="build output next to a project file is skipped, a folder of the same name elsewhere is not: the final screen">
