# LauncherMessages · nothing matched

✅ **Holds.** With the Slides filter chosen and only a text file indexed, searching "the lease where we negotiated the deposit" shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files." in the list, and the heading row still reads "0 results · 334 ms".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: nothing matched
Given no indexed file passes the chosen filters
When the user searches
Then the list shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files."
And the heading row still reads "0 results · 1 ms" or so
```

**Test data**

- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “The lease for the flat was signed in Ma…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- ~/Documents/notes.txt, a text file reading "The lease for the flat was signed in March and the deposit was negotiated down."
- the Slides filter chosen, with no slides among the indexed files

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The lease for the flat was signed in Ma…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The lease for the flat was signed in Ma…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Slides”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Slides”">

**The screen it ended on**, after: type “the lease where we negotiated the depos…” into “Search files by meaning”

<img src="final.png" width="512" alt="nothing matched: the final screen">
