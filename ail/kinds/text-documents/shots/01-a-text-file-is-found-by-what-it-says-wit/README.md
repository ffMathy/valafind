# TextDocuments · a text file is found by what it says, with the passage that matched

✅ **Holds.** Searching "who looks after the lighthouse" lists qzx7f.txt (1 result, match 0.73) with the passage "Logbook ZK4471: the lighthouse keeper repaired the foghorn before the winter storm arrived." under its name, code ZK4471 included; the details repeat it under "Why it matched".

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

- typed “Documents/qzx7f.txt” into “Path in the home folder, such as Docume…”
- typed “Logbook ZK4471: the lighthouse keeper r…” into “Contents”
- typed “who looks after the lighthouse” into “Search files by meaning”
- a text file ~/Documents/qzx7f.txt saying "Logbook ZK4471: the lighthouse keeper repaired the foghorn before the winter storm arrived."

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/qzx7f.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/qzx7f.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Logbook ZK4471: the lighthouse keeper r…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Logbook ZK4471: the lighthouse keeper r…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “who looks after the lighthouse” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “who looks after the lighthouse” into “Search files by meaning”">

6. after: wait 5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 5 s">

**The screen it ended on**, after: wait 8 s

<img src="final.png" width="512" alt="a text file is found by what it says, with the passage that matched: the final screen">
