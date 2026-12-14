# ActOnResult · the buttons of the details pane

✅ **Holds.** Clicking "Open" in the details pane opened /home/…/Documents/lease-agreement.txt and the launcher closed (step 17). After searching again and choosing the result, clicking "Show in Files" closed the launcher about 3 s later (watched screen 3 onward shows only the desktop). "Opened by the app" now lists the file and then its folder /home/…/Documents, so the file's folder was opened.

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

- typed “deposit” into “Search files by meaning”
- typed “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”
- typed “This lease agreement requires a securit…” into “Contents”
- typed “security deposit lease” into “Search files by meaning”
- typed “lease agreement security deposit” into “Search files by meaning”
- chose “Run Valafind from a terminal” in “Tool to run”
- a text file ~/Documents/lease-agreement.txt reading "This lease agreement requires a security deposit of two months' rent, refunded when the tenant moves out."

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”">

4. after: type “This lease agreement requires a securit…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “This lease agreement requires a securit…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “security deposit lease” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “security deposit lease” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 8 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 8 s">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “deposit” into “Search files by meaning”">

12. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

13. after: type “lease agreement security deposit” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “lease agreement security deposit” into “Search files by meaning”">

14. after: click “Index status and preferences”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Index status and preferences”">

15. after: click “Cancel”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Cancel”">

16. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Run Valafind from a terminal” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. 👁 watched, 1 s after click “Open”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Open”">

19. 👁 watched, 2 s after click “Open”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Open”">

20. 👁 watched, click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, click “Run tool”">

21. after: click “Open”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Open”">

22. 👁 watched, 1 s after click “Show in Files”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Show in Files”">

23. 👁 watched, 2.1 s after click “Show in Files”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.1 s after click “Show in Files”">

24. 👁 watched, 3.1 s after click “Show in Files”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3.1 s after click “Show in Files”">

25. 👁 watched, 4 s after click “Show in Files”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4 s after click “Show in Files”">

26. 👁 watched, 5 s after click “Show in Files”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 5 s after click “Show in Files”">

27. 👁 watched, 6 s after click “Show in Files”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 6 s after click “Show in Files”">

**The screen it ended on**, after: click “Show in Files”

<img src="final.png" width="512" alt="the buttons of the details pane: the final screen">
