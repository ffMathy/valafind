# ActOnResult · the buttons of the details pane

✅ **Holds.** After clicking "Open", the desktop recorded "Opened by the app: …/home/Documents/lease-deposit.txt" and the launcher closed. After reopening with Ctrl+Alt+Space, searching "lease deposit" and clicking "Show in Files", it also recorded "…/home/Documents" (the file's folder) as opened. The launcher window is gone; the desktop shows only the panel.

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
- typed “Residential lease agreement. The tenant…” into “Contents”
- typed “lease where we negotiated the deposit” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “lease deposit” into “Search files by meaning”
- a text file Documents/lease-deposit.txt about a residential lease whose security deposit was negotiated down to one month's rent

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Residential lease agreement. The tenant…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Residential lease agreement. The tenant…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “lease where we negotiated the deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “lease where we negotiated the deposit” into “Search files by meaning”">

6. 👁 watched, 0.6 s after click “Open”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.6 s after click “Open”">

7. 👁 watched, 1 s after click “Open”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Open”">

8. 👁 watched, 1.5 s after click “Open”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Open”">

9. 👁 watched, 2 s after click “Open”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Open”">

10. 👁 watched, 2.5 s after click “Open”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Open”">

11. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

12. after: click “Open”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Open”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “lease deposit” into “Search files by meaning”">

15. 👁 watched, 1.1 s after click “Show in Files”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Show in Files”">

16. 👁 watched, 2 s after click “Show in Files”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after click “Show in Files”">

17. 👁 watched, 3.1 s after click “Show in Files”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.1 s after click “Show in Files”">

18. 👁 watched, 4 s after click “Show in Files”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 4 s after click “Show in Files”">

19. 👁 watched, 5 s after click “Show in Files”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 5 s after click “Show in Files”">

20. 👁 watched, 6 s after click “Show in Files”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 6 s after click “Show in Files”">

**The screen it ended on**, after: click “Show in Files”

<img src="final.png" width="512" alt="the buttons of the details pane: the final screen">
