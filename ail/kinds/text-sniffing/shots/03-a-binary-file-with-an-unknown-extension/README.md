# TextSniffing · a binary file with an unknown extension is not indexed

✅ **Holds.** After searching for "sailing logbook", the list shows "1 result": only "sailing-notes-k7q4.txt" with its passage. "sailing-logbook-k7q4.bin", saved before the text file, is not listed, and the app says "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a binary file with an unknown extension is not indexed
Given a file "sailing-logbook-<code>.bin" of random bytes, and then a text file "sailing-notes-<code>.txt"
When the user searches for "sailing logbook" until the text file is listed
Then "sailing-logbook-<code>.bin" is not listed
```

**Test data**

- chose “Save an encoded or binary file” in “Tool to run”
- typed “sailing-logbook-k7q4.bin” into “Path in the home folder, such as Logs/r…”
- typed “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “4096” into “Text (for random bytes: how many, such …”
- chose “Save a text file” in “Tool to run”
- typed “sailing-notes-k7q4.txt” into “Path in the home folder, such as Docume…”
- typed “Sailing logbook notes: we left the harb…” into “Contents”
- typed “sailing logbook” into “Search files by meaning”
- ~/sailing-logbook-k7q4.bin: 4096 random bytes, saved first
- ~/sailing-notes-k7q4.txt: "Sailing logbook notes: we left the harbour at dawn, sailed north with a steady wind and wrote every tack in the logbook.", saved second

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “sailing-logbook-k7q4.bin” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “sailing-logbook-k7q4.bin” into “Path in the home folder, such as Logs/r…”">

4. after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

5. after: type “4096” into “Text (for random bytes: how many, such …”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “4096” into “Text (for random bytes: how many, such …”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Save a text file” in “Tool to run”">

8. after: type “sailing-notes-k7q4.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “sailing-notes-k7q4.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Sailing logbook notes: we left the harb…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Sailing logbook notes: we left the harb…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 2 s">

12. 👁 watched, 1 s after type “sailing logbook” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after type “sailing logbook” into “Search files by meaning”">

13. 👁 watched, 2 s after type “sailing logbook” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after type “sailing logbook” into “Search files by meaning”">

14. 👁 watched, 3 s after type “sailing logbook” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after type “sailing logbook” into “Search files by meaning”">

15. 👁 watched, 4 s after type “sailing logbook” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 4 s after type “sailing logbook” into “Search files by meaning”">

**The screen it ended on**, after: type “sailing logbook” into “Search files by meaning”

<img src="final.png" width="512" alt="a binary file with an unknown extension is not indexed: the final screen">
