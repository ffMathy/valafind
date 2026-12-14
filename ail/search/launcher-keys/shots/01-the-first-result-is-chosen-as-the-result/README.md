# LauncherKeys · the first result is chosen as the results come

✅ **Holds.** After searching "lecture notes", 2 results came. The first row, lecture-notes.txt, is highlighted as chosen. The details pane shows lecture-notes.txt (~/Documents, TXT · 94 B, Match 0.80, Why it matched, Preview). It showed this from the first screen with results on.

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
- typed “Meeting notes: we agreed on the project…” into “Contents”
- typed “Documents/lecture-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Lecture notes: the professor explained …” into “Contents”
- typed “lecture notes” into “Search files by meaning”
- ~/Documents/meeting-notes.txt containing "Meeting notes: we agreed on the project timeline and assigned action items for next week."
- ~/Documents/lecture-notes.txt containing "Lecture notes: the professor explained photosynthesis and the light reactions in plant cells."

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “notes” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “notes” into “Search files by meaning”">

3. after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Meeting notes: we agreed on the project…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Meeting notes: we agreed on the project…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/lecture-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/lecture-notes.txt” into “Path in the home folder, such as Docume…”">

7. after: type “Lecture notes: the professor explained …” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Lecture notes: the professor explained …” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 5 s">

10. after: wait 10 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 10 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

13. 👁 watched, 1.1 s after type “lecture notes” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after type “lecture notes” into “Search files by meaning”">

14. 👁 watched, 2 s after type “lecture notes” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after type “lecture notes” into “Search files by meaning”">

15. 👁 watched, 3.1 s after type “lecture notes” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3.1 s after type “lecture notes” into “Search files by meaning”">

**The screen it ended on**, after: type “lecture notes” into “Search files by meaning”

<img src="final.png" width="512" alt="the first result is chosen as the results come: the final screen">
