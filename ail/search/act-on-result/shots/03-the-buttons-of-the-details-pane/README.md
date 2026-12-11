# ActOnResult · the buttons of the details pane

✅ **Holds.** Clicking "Open" opened the chosen file and the launcher closed. After reopening it from the tray icon and searching "deposit" again, clicking "Show in Files" opened its folder: the desktop tools read "Opened by the app: …/home/Documents/lease-deposit.txt · …/home/Documents". The screen now shows only the desktop and panel, so the launcher closed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the buttons of the details pane
Given a result is chosen
When the user clicks "Open"
Then the file is opened and the launcher closes
When the user searches again and clicks "Show in Files"
Then the file's folder is opened and the launcher closes
```

**Test data**

- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat on Elm Str…” into “Contents”
- typed “deposit” into “Search files by meaning”
- a text file ~/Documents/lease-deposit.txt about a lease deposit, found by searching "deposit"

**Steps** (13)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lease agreement for the flat on Elm Str…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lease agreement for the flat on Elm Str…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “deposit” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “deposit” into “Search files by meaning”">

5. before: type “deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “deposit” into “Search files by meaning”">

6. before: click “Open”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Open”">

7. 👁 watched, 1.1 s after click “Open”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.1 s after click “Open”">

8. 👁 watched, 2 s after click “Open”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2 s after click “Open”">

9. 👁 watched, wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, wait 1.5 s">

10. before: click “Show in Files”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Show in Files”">

11. 👁 watched, 1 s after click “Show in Files”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 1 s after click “Show in Files”">

12. 👁 watched, 2 s after click “Show in Files”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 2 s after click “Show in Files”">

13. 👁 watched, 3 s after click “Show in Files”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 3 s after click “Show in Files”">

**The screen it ended on**

<img src="final.png" width="480" alt="the buttons of the details pane: the final screen">
