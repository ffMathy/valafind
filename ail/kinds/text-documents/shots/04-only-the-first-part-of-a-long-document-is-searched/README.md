# TextDocuments · only the first part of a long document is searched

✅ **Holds.** After indexing (the footer reads "Up to date"), searching "an astronaut repairing a solar panel" lists only notes-7q.txt at 0.53. Its line in the list, its "Why it matched" and its Preview (whose whole text in the accessibility tree ends "Plain filler words follow here, …") show only filler. "AST-4821" and the astronaut sentence appear nowhere.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: only the first part of a long document is searched
Given a text file of 40,000 characters of filler, ending "The astronaut floated outside the space station to
repair a solar panel, mission <code>.", indexed (the footer reads "Up to date") before the search
When the user searches for "an astronaut repairing a solar panel"
Then the code is not shown anywhere
```

**Test data**

- chose “Save a long text file” in “Tool to run”
- typed “Documents/notes-7q.txt” into “Path in the home folder, such as Docume…”
- typed “40000” into “Characters of filler before the ending,…”
- typed “The astronaut floated outside the space…” into “The ending, a sentence”
- typed “an astronaut repairing a solar panel” into “Search files by meaning”
- ~/Documents/notes-7q.txt: 40,000 characters of filler ending "The astronaut floated outside the space station to repair a solar panel, mission AST-4821." (40,092 characters)

**Steps** (14)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a long text file” in “Tool to run”">

2. before: type “Documents/notes-7q.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/notes-7q.txt” into “Path in the home folder, such as Docume…”">

3. before: type “40000” into “Characters of filler before the ending,…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “40000” into “Characters of filler before the ending,…”">

4. before: type “The astronaut floated outside the space…” into “The ending, a sentence”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “The astronaut floated outside the space…” into “The ending, a sentence”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: wait 3 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 3 s">

7. before: wait 5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 5 s">

8. before: wait 8 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 8 s">

9. before: wait 10 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 10 s">

10. before: type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “an astronaut repairing a solar panel” into “Search files by meaning”">

11. before: wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2 s">

12. before: press Control+End on “Plain filler words follow here, carryin…”<br>
   <img src="step-12.png" width="320" alt="step 12: before: press Control+End on “Plain filler words follow here, carryin…”">

13. before: click “Page down”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Page down”">

14. before: press Tab on “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: before: press Tab on “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="only the first part of a long document is searched: the final screen">
