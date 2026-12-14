# TextDocuments · a text file is found by what it says, with the passage that matched

✅ **Holds.** Searching "who looks after the lighthouse" lists zx91qf.txt (~/Documents, 0.72) with the passage "Logbook K7Q42: the lighthouse keeper repaired the foghorn before the winter storm arrived." under its name. The code K7Q42 is included, and the details repeat it under "Why it matched".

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

- typed “Documents/zx91qf.txt” into “Path in the home folder, such as Docume…”
- typed “Logbook K7Q42: the lighthouse keeper re…” into “Contents”
- typed “who looks after the lighthouse” into “Search files by meaning”
- a text file ~/Documents/zx91qf.txt saying "Logbook K7Q42: the lighthouse keeper repaired the foghorn before the winter storm arrived."

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/zx91qf.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/zx91qf.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Logbook K7Q42: the lighthouse keeper re…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Logbook K7Q42: the lighthouse keeper re…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

**The screen it ended on**, after: type “who looks after the lighthouse” into “Search files by meaning”

<img src="final.png" width="512" alt="a text file is found by what it says, with the passage that matched: the final screen">
