# NameOnly · a video no decoder can read is still found by its name

✅ **Holds.** After searching for "sailing trip to Norway", the app shows "1 result" under "Best matches by meaning", and the row is "sailing-trip-to-norway-7Q4K.mp4" (match 0.76), the file saved as 4096 random bytes.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a video no decoder can read is still found by its name
Given a file "sailing-trip-to-norway-<code>.mp4" of random bytes
When the user searches for "sailing trip to Norway"
Then the file is listed
```

**Test data**

- chose “Save an encoded or binary file” in “Tool to run”
- typed “sailing-trip-to-norway-7Q4K.mp4” into “Path in the home folder, such as Logs/r…”
- typed “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “4096” into “Text (for random bytes: how many, such …”
- typed “sailing trip to Norway” into “Search files by meaning”
- a file ~/sailing-trip-to-norway-7Q4K.mp4 of 4096 random bytes, saved in the home folder

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “sailing-trip-to-norway-7Q4K.mp4” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “sailing-trip-to-norway-7Q4K.mp4” into “Path in the home folder, such as Logs/r…”">

4. after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

5. after: type “4096” into “Text (for random bytes: how many, such …”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “4096” into “Text (for random bytes: how many, such …”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “sailing trip to Norway” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a video no decoder can read is still found by its name: the final screen">
