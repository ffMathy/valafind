# TextDocuments · a text file is found by what it says, with the passage that matched

✅ **Holds.** Searching "who looks after the lighthouse" lists qzx81.txt (1 result, 0.71) with the passage "Logbook K7Q2M: the lighthouse keeper repaired the foghorn before the winter storm arrived." under its name, code K7Q2M included; the details repeat it under "Why it matched" and in the preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text file is found by what it says, with the passage that matched
Given a text file with a name that means nothing, which says "Logbook <code>: the lighthouse keeper repaired the
foghorn before the winter storm arrived."
When the user searches for "who looks after the lighthouse"
Then the file is listed with that passage, code included
```

**Test data**

- typed “Documents/qzx81.txt” into “Path in the home folder, such as Docume…”
- typed “Logbook K7Q2M: the lighthouse keeper re…” into “Contents”
- typed “who looks after the lighthouse” into “Search files by meaning”
- a text file ~/Documents/qzx81.txt saying "Logbook K7Q2M: the lighthouse keeper repaired the foghorn before the winter storm arrived."

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/qzx81.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/qzx81.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Logbook K7Q2M: the lighthouse keeper re…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Logbook K7Q2M: the lighthouse keeper re…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “who looks after the lighthouse” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “who looks after the lighthouse” into “Search files by meaning”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

6. 👁 watched, 2 s after wait 3 s<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after wait 3 s">

7. 👁 watched, 4 s after wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 4 s after wait 3 s">

8. 👁 watched, 6.1 s after wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 6.1 s after wait 3 s">

9. 👁 watched, 8 s after wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 8 s after wait 3 s">

10. 👁 watched, 10 s after wait 3 s<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 10 s after wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a text file is found by what it says, with the passage that matched: the final screen">
