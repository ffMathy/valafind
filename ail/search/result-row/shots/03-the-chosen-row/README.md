# ResultRow · the chosen row

✅ **Holds.** After clicking it, the lease_notes.txt row has a light blue background. The details pane beside the list shows the same file: "lease_notes.txt", "~/Documents", "TXT · 95 B · Modified Today 08:27", Match 0.83, and its excerpt and preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”
- typed “Lease notes: we negotiated the apartmen…” into “Contents”
- typed “apartment lease deposit” into “Search files by meaning”
- a text file ~/Documents/lease_notes.txt reading "Lease notes: we negotiated the apartment deposit down to two months of rent with the landlord.", found by searching "apartment lease deposit"

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease notes: we negotiated the apartmen…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease notes: we negotiated the apartmen…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “apartment lease deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “apartment lease deposit” into “Search files by meaning”">

6. after: type “apartment lease deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “apartment lease deposit” into “Search files by meaning”">

**The screen it ended on**, after: click “lease_notes.txt”

<img src="final.png" width="512" alt="the chosen row: the final screen">
