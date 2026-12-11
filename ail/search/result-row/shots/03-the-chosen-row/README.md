# ResultRow · the chosen row

✅ **Holds.** After clicking the only result, its row (lease_notes.txt, "~/Documents/Bolig · Today 06:30") has a light blue background. The details pane beside the list shows that same file: "lease_notes.txt", "~/Documents/Bolig", "TXT · 87 B · Modified Today 06:30", match 0.89, and its preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “Documents/Bolig/lease_notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the lease for the flat: we neg…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- a text file ~/Documents/Bolig/lease_notes.txt reading "Notes on the lease for the flat: we negotiated the deposit down to two months of rent.", found by searching "the lease where we negotiated the deposit"

**Steps** (6)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/Bolig/lease_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/Bolig/lease_notes.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on the lease for the flat: we neg…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on the lease for the flat: we neg…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

5. before: wait 2 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 2 s">

6. before: click “~/Documents/Bolig · Today 06:30”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “~/Documents/Bolig · Today 06:30”">

**The screen it ended on**

<img src="final.png" width="480" alt="the chosen row: the final screen">
