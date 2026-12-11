# NameOnly · a video no decoder can read is still found by its name

✅ **Holds.** After searching "sailing trip to Norway", the results show "1 result": the row "sailing-trip-to-norway-k7q2.mp4" (~/Videos · Today 09:22), match 0.78, with the video camera icon. The file is listed although its content is 4096 random bytes that no decoder can read.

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
- typed “Videos/sailing-trip-to-norway-k7q2.mp4” into “Path in the home folder, such as Logs/r…”
- typed “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “4096” into “Text (for random bytes: how many, such …”
- typed “sailing trip to Norway” into “Search files by meaning”
- ~/Videos/sailing-trip-to-norway-k7q2.mp4, 4096 random bytes

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save an encoded or binary file” in “Tool to run”">

2. before: type “Videos/sailing-trip-to-norway-k7q2.mp4” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Videos/sailing-trip-to-norway-k7q2.mp4” into “Path in the home folder, such as Logs/r…”">

3. before: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

4. before: type “4096” into “Text (for random bytes: how many, such …”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “4096” into “Text (for random bytes: how many, such …”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “sailing trip to Norway” into “Search files by meaning”">

7. 👁 watched, 1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1 s after type “sailing trip to Norway” into “Search files by meaning”">

8. 👁 watched, 2 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2 s after type “sailing trip to Norway” into “Search files by meaning”">

9. 👁 watched, 3 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 3 s after type “sailing trip to Norway” into “Search files by meaning”">

10. 👁 watched, 4 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 4 s after type “sailing trip to Norway” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a video no decoder can read is still found by its name: the final screen">
