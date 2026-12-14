# ResultRow · the chosen row

✅ **Holds.** After clicking the row, the chosen row "lease_deposit.txt" (~/Documents/Bolig · Today 12:02, 0.86) has a light blue background. The details pane beside the list shows that file: "lease_deposit.txt", "~/Documents/Bolig", "TXT · 107 B · Modified Today 12:02", Match 0.86, and its preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “Documents/Bolig/lease_deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the apartment. We n…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- a text file ~/Documents/Bolig/lease_deposit.txt about negotiating a lease deposit, found by searching "the lease where we negotiated the deposit"

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Bolig/lease_deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Bolig/lease_deposit.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the apartment. We n…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the apartment. We n…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

**The screen it ended on**, after: click “lease_deposit.txt”

<img src="final.png" width="512" alt="the chosen row: the final screen">
