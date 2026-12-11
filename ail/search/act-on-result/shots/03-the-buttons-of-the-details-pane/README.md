# ActOnResult · the buttons of the details pane

✅ **Holds.** Clicking "Open" on the chosen result opened /home/user/valafind/.ail/desktop/1/state/home/Documents/lease-deposit.txt and closed the launcher. After reopening the launcher, searching again and clicking "Show in Files", the status reads "Opened by the app: …/Documents/lease-deposit.txt · …/home/Documents", so the file's folder was opened, and the desktop shows only the xfce4-panel, so the launcher closed.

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
- typed “lease deposit” into “Search files by meaning”
- typed “security deposit for the flat” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- a text file Documents/lease-deposit.txt about a lease whose security deposit was negotiated down to one month's rent, found by searching "security deposit for the flat"

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the flat on Elm Str…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the flat on Elm Str…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “lease deposit” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: type “security deposit for the flat” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “security deposit for the flat” into “Search files by meaning”">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. 👁 watched, 0.6 s after click “Open”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Open”">

10. 👁 watched, 1.1 s after click “Open”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Open”">

11. 👁 watched, 1.5 s after click “Open”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Open”">

12. 👁 watched, 2 s after click “Open”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Open”">

13. 👁 watched, 2.6 s after click “Open”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.6 s after click “Open”">

14. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

15. after: click “Open”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Open”">

16. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Tap”">

17. 👁 watched, click “Show in Files”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, click “Show in Files”">

18. 👁 watched, 1.1 s after click “Show in Files”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Show in Files”">

19. 👁 watched, 2.1 s after click “Show in Files”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after click “Show in Files”">

20. 👁 watched, 3.1 s after click “Show in Files”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.1 s after click “Show in Files”">

21. 👁 watched, 4.1 s after click “Show in Files”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 4.1 s after click “Show in Files”">

22. 👁 watched, 5.1 s after click “Show in Files”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 5.1 s after click “Show in Files”">

23. 👁 watched, 6.1 s after click “Show in Files”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 6.1 s after click “Show in Files”">

24. 👁 watched, 7.1 s after click “Show in Files”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 7.1 s after click “Show in Files”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the buttons of the details pane: the final screen">
