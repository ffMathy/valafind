# LauncherKeys · the first result is chosen as the results come

✅ **Holds.** After searching "meeting notes travel budget", the results came in ("1 result · 709 ms"). The first row, meeting-notes.txt (~/Documents, 0.84), is highlighted as chosen. The details pane shows that same file: meeting-notes.txt, ~/Documents, Match 0.84, why it matched, its preview, and Open, Show in Files and Copy Path. No click or key was needed to choose it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the first result is chosen as the results come
When the user searches
Then the first result is chosen and the details pane shows it
```

**Test data**

- typed “notes” into “Search files by meaning”
- typed “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: we discussed the travel …” into “Contents”
- typed “meeting notes travel budget” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as normal” into “How it starts: as normal, without the m…”
- a text file ~/Documents/meeting-notes.txt containing "Meeting notes: we discussed the travel budget and the project timeline for next quarter."

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 1.1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 1.1 s after type “notes” into “Search files by meaning”">

3. 👁 watched, 2.1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 2.1 s after type “notes” into “Search files by meaning”">

4. 👁 watched, type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”">

5. after: type “notes” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “notes” into “Search files by meaning”">

6. after: type “Meeting notes: we discussed the travel …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Meeting notes: we discussed the travel …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 5 s">

10. after: wait 8 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 8 s">

11. after: wait 10 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 10 s">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. 👁 watched, 1.1 s after type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after type “meeting notes travel budget” into “Search files by meaning”">

14. 👁 watched, 2.1 s after type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after type “meeting notes travel budget” into “Search files by meaning”">

15. 👁 watched, 3.1 s after type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3.1 s after type “meeting notes travel budget” into “Search files by meaning”">

16. 👁 watched, choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, choose “Restart Valafind (also without the mode…” in “Tool to run”">

17. after: type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “meeting notes travel budget” into “Search files by meaning”">

18. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “as normal” into “How it starts: as normal, without the m…”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 8 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 8 s">

21. after: wait 3 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 3 s">

22. 👁 watched, 0.8 s after type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.8 s after type “meeting notes travel budget” into “Search files by meaning”">

23. 👁 watched, 1.6 s after type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after type “meeting notes travel budget” into “Search files by meaning”">

24. 👁 watched, 2.3 s after type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.3 s after type “meeting notes travel budget” into “Search files by meaning”">

25. 👁 watched, 3.1 s after type “meeting notes travel budget” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3.1 s after type “meeting notes travel budget” into “Search files by meaning”">

**The screen it ended on**, after: type “meeting notes travel budget” into “Search files by meaning”

<img src="final.png" width="512" alt="the first result is chosen as the results come: the final screen">
