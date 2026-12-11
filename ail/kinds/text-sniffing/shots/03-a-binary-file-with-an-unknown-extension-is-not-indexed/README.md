# TextSniffing · a binary file with an unknown extension is not indexed

✅ **Holds.** Searching "sailing logbook" shows "1 result": only sailing-notes-7Q4K.txt with its passage. sailing-logbook-7Q4K.bin is not listed, even though the home-folder listing shows ~/Documents/sailing-logbook-7Q4K.bin exists.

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
- typed “Documents/sailing-logbook-7Q4K.bin” into “Path in the home folder, such as Logs/r…”
- typed “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “4096” into “Text (for random bytes: how many, such …”
- chose “Save a text file” in “Tool to run”
- typed “Documents/sailing-notes-7Q4K.txt” into “Path in the home folder, such as Docume…”
- typed “Sailing notes 7Q4K: our logbook from th…” into “Contents”
- typed “sailing logbook” into “Search files by meaning”
- chose “List the home folder” in “Tool to run”
- ~/Documents/sailing-logbook-7Q4K.bin: 4096 random bytes
- ~/Documents/sailing-notes-7Q4K.txt: "Sailing notes 7Q4K: our logbook from the summer trip along the coast, wind and harbours each day."

**Steps** (14)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save an encoded or binary file” in “Tool to run”">

2. before: type “Documents/sailing-logbook-7Q4K.bin” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/sailing-logbook-7Q4K.bin” into “Path in the home folder, such as Logs/r…”">

3. before: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

4. before: type “4096” into “Text (for random bytes: how many, such …”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “4096” into “Text (for random bytes: how many, such …”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: choose “Save a text file” in “Tool to run”<br>
   <img src="step-06.png" width="320" alt="step 6: before: choose “Save a text file” in “Tool to run”">

7. before: type “Documents/sailing-notes-7Q4K.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Documents/sailing-notes-7Q4K.txt” into “Path in the home folder, such as Docume…”">

8. before: type “Sailing notes 7Q4K: our logbook from th…” into “Contents”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Sailing notes 7Q4K: our logbook from th…” into “Contents”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1.5 s">

11. before: wait 3 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 3 s">

12. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-12.png" width="320" alt="step 12: before: choose “List the home folder” in “Tool to run”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a binary file with an unknown extension is not indexed: the final screen">
