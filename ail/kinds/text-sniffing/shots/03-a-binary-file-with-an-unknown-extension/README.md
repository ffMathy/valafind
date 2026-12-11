# TextSniffing · a binary file with an unknown extension is not indexed

✅ **Holds.** After saving sailing-logbook-k7q2.bin (4096 random bytes) and then sailing-notes-k7q2.txt, searching "sailing logbook" shows "1 result": only sailing-notes-k7q2.txt with its passage "Sailing logbook notes: we sailed…". sailing-logbook-k7q2.bin is not listed, not even by its name.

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
- typed “sailing-logbook-k7q2.bin” into “Path in the home folder, such as Logs/r…”
- typed “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “4096” into “Text (for random bytes: how many, such …”
- chose “Save a text file” in “Tool to run”
- typed “sailing-notes-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Sailing logbook notes: we sailed from t…” into “Contents”
- typed “sailing logbook” into “Search files by meaning”
- ~/sailing-logbook-k7q2.bin: 4096 random bytes, saved first
- ~/sailing-notes-k7q2.txt: "Sailing logbook notes: we sailed from the harbour at dawn, wind from the west, and anchored in the bay by noon.", saved after it

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “sailing-logbook-k7q2.bin” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “sailing-logbook-k7q2.bin” into “Path in the home folder, such as Logs/r…”">

4. after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

5. after: type “4096” into “Text (for random bytes: how many, such …”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “4096” into “Text (for random bytes: how many, such …”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Save a text file” in “Tool to run”">

8. after: type “sailing-notes-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “sailing-notes-k7q2.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Sailing logbook notes: we sailed from t…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Sailing logbook notes: we sailed from t…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

**The screen it ended on**, after: type “sailing logbook” into “Search files by meaning”

<img src="final.png" width="512" alt="a binary file with an unknown extension is not indexed: the final screen">
