# TextSniffing · a UTF-16 text file without a byte order mark is read

✅ **Holds.** Searching "frost in the greenhouse" lists greenhouse-night-7Q4K (~/Logs, score 0.81) with its passage "Night 3M8R: the greenhouse heater switched on because frost was coming." The words greenhouse and frost are highlighted. The details panel shows "FILE · 144 B", so the UTF-16LE text was read correctly.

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
- typed “Logs/greenhouse-night-7Q4K” into “Path in the home folder, such as Logs/r…”
- typed “utf-16le” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “Night 3M8R: the greenhouse heater switc…” into “Text (for random bytes: how many, such …”
- typed “frost in the greenhouse” into “Search files by meaning”
- ~/Logs/greenhouse-night-7Q4K, no extension, saved as UTF-16LE without a byte order mark (144 bytes): "Night 3M8R: the greenhouse heater switched on because frost was coming."

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “Logs/greenhouse-night-7Q4K” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Logs/greenhouse-night-7Q4K” into “Path in the home folder, such as Logs/r…”">

4. after: type “utf-16le” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “utf-16le” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

5. after: type “Night 3M8R: the greenhouse heater switc…” into “Text (for random bytes: how many, such …”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Night 3M8R: the greenhouse heater switc…” into “Text (for random bytes: how many, such …”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

**The screen it ended on**, after: type “frost in the greenhouse” into “Search files by meaning”

<img src="final.png" width="512" alt="a UTF-16 text file without a byte order mark is read: the final screen">
