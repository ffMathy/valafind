# ActOnResult · Ctrl+Enter shows the file in the file manager

✅ **Holds.** After tapping Ctrl+Enter with lease-deposit.txt chosen, the launcher window closed: only the xfce4-panel window remains on the desktop. The desktop tools report "Opened by the app: /home/user/valafind/.ail/desktop/2/state/home/Documents", the chosen file's folder, which is the fallback when no file manager answers.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Enter shows the file in the file manager
Given a result is chosen
When the user presses Ctrl+Enter
Then the file manager is asked to show the file; with no file manager answering, the file's folder is opened
And the launcher closes
```

**Test data**

- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat on Elm Str…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- typed “ctrl+enter” into “Keys to hold, such as ctrl+v”
- a text file Documents/lease-deposit.txt about negotiating the lease deposit down to one month's rent, found by searching and chosen with a click

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the flat on Elm Str…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the flat on Elm Str…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

6. after: wait 4 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 4 s">

7. after: click “lease-deposit.txt”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “lease-deposit.txt”">

8. after: type “ctrl+enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+enter” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Tap”">

10. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Tap”">

11. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Tap”">

12. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 4 s after click “Tap”">

13. 👁 watched, 5 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 5 s after click “Tap”">

14. 👁 watched, 6 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Ctrl+Enter shows the file in the file manager: the final screen">
