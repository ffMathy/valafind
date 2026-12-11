# ResultRow · the chosen row

✅ **Holds.** After clicking the garden_plan.txt row, that row has a light blue background and the lease_notes.txt row does not. The details pane beside the list shows garden_plan.txt: "~/Documents", "TXT · 92 B · Modified Today 11:49", Match 0.58, and its garden text under Why it matched and Preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the apartment lease: we negoti…” into “Contents”
- typed “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”
- typed “Garden plan for spring: plant tomatoes …” into “Contents”
- typed “lease where we negotiated the deposit” into “Search files by meaning”
- ~/Documents/lease_notes.txt with a sentence about negotiating the apartment lease deposit
- ~/Documents/garden_plan.txt with a sentence about a spring garden plan
- a search for "lease where we negotiated the deposit" that returned both files

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease_notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the apartment lease: we negoti…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the apartment lease: we negoti…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Garden plan for spring: plant tomatoes …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Garden plan for spring: plant tomatoes …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “lease where we negotiated the deposit” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “lease where we negotiated the deposit” into “Search files by meaning”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: click “garden_plan.txt”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “garden_plan.txt”">

**The screen it ended on**, after: click “Garden plan for spring: plant tomatoes …”

<img src="final.png" width="512" alt="the chosen row: the final screen">
