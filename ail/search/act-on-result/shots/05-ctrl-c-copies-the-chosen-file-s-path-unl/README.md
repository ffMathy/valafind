# ActOnResult · Ctrl+C copies the chosen file's path unless text is selected in the search box

✅ **Holds.** With "deposit" typed and lease.txt chosen, Ctrl+C put the file's full path on the clipboard (/home/user/valafind/.ail/desktop/1/state/home/Documents/lease.txt). After Ctrl+A and Ctrl+C in the search box, where "deposit" is shown selected, the clipboard tool reads "Run 3, Read the clipboard: done (deposit)".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+C copies the chosen file's path unless text is selected in the search box
Given the question "deposit" is typed and a result is chosen
When the user presses Ctrl+C
Then the clipboard holds the chosen file's full path
When the user selects the question with Ctrl+A and presses Ctrl+C
Then the clipboard holds "deposit"
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “This is the lease for the flat. We nego…” into “Contents”
- typed “deposit” into “Search files by meaning”
- chose “Read the clipboard” in “Tool to run”
- a text file Documents/lease.txt in the home folder: "This is the lease for the flat. We negotiated the deposit with the landlord: the deposit is two months of rent."

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “This is the lease for the flat. We nego…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “This is the lease for the flat. We nego…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “deposit” into “Search files by meaning”">

6. after: press Control+c on “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press Control+c on “Search files by meaning”">

7. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Read the clipboard” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: press Control+a on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Control+a on “Search files by meaning”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Ctrl+C copies the chosen file's path unless text is selected in the search box: the final screen">
