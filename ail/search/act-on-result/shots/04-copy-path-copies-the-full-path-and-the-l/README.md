# ActOnResult · Copy Path copies the full path and the launcher stays open

✅ **Holds.** After clicking "Copy Path" with lease-notes.txt chosen, reading the clipboard gives the full path "/home/user/valafind/.ail/desktop/0/state/home/Documents/lease-notes.txt" (the app's home folder is that state/home directory). The Valafind window is still open, still showing the search "deposit" with lease-notes.txt chosen.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Copy Path copies the full path and the launcher stays open
Given a result is chosen
When the user clicks "Copy Path"
Then the clipboard holds the file's full path, and the launcher stays open
```

**Test data**

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Lease notes: we negotiated the deposit …” into “Contents”
- typed “deposit” into “Search files by meaning”
- chose “Read the clipboard” in “Tool to run”
- a text file ~/Documents/lease-notes.txt reading "Lease notes: we negotiated the deposit down to one month's rent with the landlord."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease notes: we negotiated the deposit …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease notes: we negotiated the deposit …” into “Contents”">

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
