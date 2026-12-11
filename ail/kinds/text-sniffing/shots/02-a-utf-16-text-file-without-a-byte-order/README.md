# TextSniffing · a UTF-16 text file without a byte order mark is read

✅ **Holds.** Searching "frost in the greenhouse" lists greenhouse-log-4817 (~/Documents, match 0.84) with the passage "Night 9253: the greenhouse heater switched on because frost was coming." The details show FILE · 144 B, so the UTF-16LE file without a byte order mark was read as text.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a UTF-16 text file without a byte order mark is read
Given a log file written by a Windows tool in UTF-16 without a byte order mark that says "Night <other code>: the
greenhouse heater switched on because frost was coming."
When the user searches for "frost in the greenhouse"
Then the file is listed with its passage
```

**Test data**

- chose “Save an encoded or binary file” in “Tool to run”
- typed “Documents/greenhouse-log-4817” into “Path in the home folder, such as Logs/r…”
- typed “utf-16le” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “Night 9253: the greenhouse heater switc…” into “Text (for random bytes: how many, such …”
- typed “frost in the greenhouse” into “Search files by meaning”
- ~/Documents/greenhouse-log-4817, no extension, saved as UTF-16LE without a byte order mark (144 bytes), saying "Night 9253: the greenhouse heater switched on because frost was coming."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “Documents/greenhouse-log-4817” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/greenhouse-log-4817” into “Path in the home folder, such as Logs/r…”">

4. after: type “utf-16le” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “utf-16le” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

5. after: type “Night 9253: the greenhouse heater switc…” into “Text (for random bytes: how many, such …”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Night 9253: the greenhouse heater switc…” into “Text (for random bytes: how many, such …”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “frost in the greenhouse” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “frost in the greenhouse” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a UTF-16 text file without a byte order mark is read: the final screen">
