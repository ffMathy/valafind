# ActOnResult · a click chooses a result, a double click opens it

✅ **Holds.** With three results (retro-notes.txt, standup-notes.txt, meeting-notes.txt), clicking the third row highlighted it. The details pane showed it: "meeting-notes.txt", ~/Documents, "TXT · 96 B", match 0.82, and its own text as the preview. The double click on that row opened the file; the desktop reports "Opened by the app: …/home/Documents/meeting-notes.txt". The launcher window then closed, leaving the empty desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a click chooses a result, a double click opens it
Given three results
When the user clicks the third
Then it is chosen and the details pane shows it
When the user double-clicks it
Then it is opened and the launcher closes
```

**Test data**

- typed “notes” into “Search files by meaning”
- typed “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes from the weekly team meet…” into “Contents”
- typed “Documents/standup-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Standup notes from the daily team meeti…” into “Contents”
- typed “Documents/retro-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Retro notes from the team retrospective…” into “Contents”
- typed “meeting notes” into “Search files by meaning”
- typed “team meeting notes” into “Search files by meaning”
- typed “notes from a team meeting” into “Search files by meaning”
- three text files in ~/Documents: meeting-notes.txt (weekly team meeting notes), standup-notes.txt (daily team meeting standup notes), retro-notes.txt (team retrospective meeting notes); searched "notes from a team meeting"

**Steps** (28)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “notes” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “notes” into “Search files by meaning”">

3. after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Meeting notes from the weekly team meet…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Meeting notes from the weekly team meet…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/standup-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/standup-notes.txt” into “Path in the home folder, such as Docume…”">

7. after: type “Standup notes from the daily team meeti…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Standup notes from the daily team meeti…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Documents/retro-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/retro-notes.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Retro notes from the team retrospective…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Retro notes from the team retrospective…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “meeting notes” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “meeting notes” into “Search files by meaning”">

13. after: wait 5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 5 s">

14. after: wait 10 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 10 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 20 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 20 s">

17. after: wait 30 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 30 s">

18. after: click “Index status and preferences”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Index status and preferences”">

19. after: click “Cancel”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Cancel”">

20. after: click “Tray icon”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tray icon”">

21. after: type “team meeting notes” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “team meeting notes” into “Search files by meaning”">

22. after: type “notes from a team meeting” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “notes from a team meeting” into “Search files by meaning”">

23. after: click “standup-notes.txt”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “standup-notes.txt”">

24. after: click “Meeting notes from the weekly team meet…”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Meeting notes from the weekly team meet…”">

25. after: click “Double-click the next click”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Double-click the next click”">

26. 👁 watched, 1.1 s after click “Meeting notes from the weekly team meet…”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after click “Meeting notes from the weekly team meet…”">

27. 👁 watched, 2 s after click “Meeting notes from the weekly team meet…”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after click “Meeting notes from the weekly team meet…”">

28. 👁 watched, 3 s after click “Meeting notes from the weekly team meet…”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after click “Meeting notes from the weekly team meet…”">

**The screen it ended on**, after: click “Meeting notes from the weekly team meet…”

<img src="final.png" width="512" alt="a click chooses a result, a double click opens it: the final screen">
