# ResultRow · the chosen row

✅ **Holds.** After clicking it, the only result row ("lease_notes.txt", "~/Documents · Today 13:03", 0.87) has a light blue background. The details pane beside the list shows that file: "lease_notes.txt", "~/Documents", "TXT · 102 B · Modified Today 13:03", Match 0.87, and its text under "Why it matched" and "Preview".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the apartment lease: we negoti…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- a text file ~/Documents/lease_notes.txt reading "Notes on the apartment lease: we negotiated the deposit down to two months of rent with the landlord.", found by searching "the lease where we negotiated the deposit"

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the apartment lease: we negoti…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the apartment lease: we negoti…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

**The screen it ended on**, after: click “lease_notes.txt”

<img src="final.png" width="512" alt="the chosen row: the final screen">
