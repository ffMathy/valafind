# ActOnResult · the buttons of the details pane

✅ **Holds.** Clicking "Open" opened the file ("Opened by the app: .../home/Documents/lease.txt") and the launcher closed. After summoning the launcher and searching again, clicking "Show in Files" opened the file's folder (the list now also ends with ".../home/Documents") and the launcher closed: the desktop shows no Valafind window, only the panel with the tray icon.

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

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “This is the lease for the flat on Mill …” into “Contents”
- typed “deposit” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “rent deposit” into “Search files by meaning”
- a text file Documents/lease.txt about the lease for the flat on Mill Street, with the deposit negotiated down to one month of rent
- a first search for "deposit" with lease.txt chosen, then a second search for "rent deposit" with lease.txt chosen

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “This is the lease for the flat on Mill …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “This is the lease for the flat on Mill …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “deposit” into “Search files by meaning”">

6. 👁 watched, 0.5 s after click “Open”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Open”">

7. 👁 watched, 1 s after click “Open”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Open”">

8. 👁 watched, 1.5 s after click “Open”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Open”">

9. 👁 watched, 2 s after click “Open”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Open”">

10. 👁 watched, 2.5 s after click “Open”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Open”">

11. 👁 watched, 3.1 s after click “Open”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.1 s after click “Open”">

12. 👁 watched, 3.6 s after click “Open”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.6 s after click “Open”">

13. 👁 watched, 4.1 s after click “Open”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 4.1 s after click “Open”">

14. after: click “Open”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Open”">

15. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

16. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Tap”">

17. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Tap”">

18. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Tap”">

19. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Tap”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “rent deposit” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “rent deposit” into “Search files by meaning”">

22. 👁 watched, 1 s after click “Show in Files”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Show in Files”">

23. 👁 watched, 2 s after click “Show in Files”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Show in Files”">

24. 👁 watched, 3 s after click “Show in Files”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3 s after click “Show in Files”">

25. 👁 watched, 4 s after click “Show in Files”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4 s after click “Show in Files”">

26. 👁 watched, 5 s after click “Show in Files”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 5 s after click “Show in Files”">

27. 👁 watched, 6 s after click “Show in Files”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 6 s after click “Show in Files”">

28. 👁 watched, 7 s after click “Show in Files”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 7 s after click “Show in Files”">

29. 👁 watched, 8 s after click “Show in Files”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 8 s after click “Show in Files”">

**The screen it ended on**, after: click “Show in Files”

<img src="final.png" width="512" alt="the buttons of the details pane: the final screen">
