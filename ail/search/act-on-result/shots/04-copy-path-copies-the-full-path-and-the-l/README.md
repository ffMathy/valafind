# ActOnResult · Copy Path copies the full path and the launcher stays open

✅ **Holds.** After clicking "Copy Path" with lease.txt chosen, reading the clipboard gives "/home/user/valafind/.ail/desktop/3/state/home/Documents/lease.txt", the file's full path (~/Documents/lease.txt in the app's home folder), and the launcher window is still open showing the search "deposit", the result and its details pane.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Copy Path copies the full path and the launcher stays open
Given a result is chosen
When the user clicks "Copy Path"
Then the clipboard holds the file's full path, and the launcher stays open
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The lease for the flat. We negotiated t…” into “Contents”
- typed “deposit” into “Search files by meaning”
- chose “Read the clipboard” in “Tool to run”
- a text file Documents/lease.txt in the home folder: "The lease for the flat. We negotiated the deposit down to two months of rent."
- a search for "deposit" with lease.txt as the one, chosen result

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The lease for the flat. We negotiated t…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The lease for the flat. We negotiated t…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “deposit” into “Search files by meaning”">

6. after: click “Copy Path”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Copy Path”">

7. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Copy Path copies the full path and the launcher stays open: the final screen">
