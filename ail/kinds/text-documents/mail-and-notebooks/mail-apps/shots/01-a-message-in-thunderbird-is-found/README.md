# MailApps · a message in Thunderbird is found

✅ **Holds.** After searching for "when do I see the dentist", the only result is "Inbox" (~/.thunderbird/ab12cd34.default-release/Mail/Local Folders, 0.73). Its passage holds the code: "Subject: Dentist appointment … Your teeth cleaning QX7314 is booked for Tuesday at nine." The list row cuts the passage visually, and the details pane shows it in full under "Why it matched".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a message in Thunderbird is found
Given Thunderbird's Inbox holds a message "Dentist appointment" that says "Your teeth cleaning <code> is
booked for Tuesday at nine."
When the user searches for "when do I see the dentist"
Then the Inbox is listed with a passage that holds the code
```

**Test data**

- chose “Save an encoded or binary file” in “Tool to run”
- typed “.thunderbird/ab12cd34.default-release/M…” into “Path in the home folder, such as Logs/r…”
- typed “latin-1” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “From - Mon Dec 28 09:15:00 2026
X-Mozil…” into “Text (for random bytes: how many, such …”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/ab12cd34.default-release/M…” into “Path in the home folder, such as .confi…”
- typed “when do I see the dentist” into “Search files by meaning”
- a Thunderbird Inbox (mbox, 376 bytes) at ~/.thunderbird/ab12cd34.default-release/Mail/Local Folders/Inbox, holding one message "Dentist appointment" from Smile Clinic to Ada: "Your teeth cleaning QX7314 is booked for Tuesday at nine."

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “.thunderbird/ab12cd34.default-release/M…” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “.thunderbird/ab12cd34.default-release/M…” into “Path in the home folder, such as Logs/r…”">

4. after: type “latin-1” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “latin-1” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

5. after: type “From - Mon Dec 28 09:15:00 2026
X-Mozil…” into “Text (for random bytes: how many, such …”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “From - Mon Dec 28 09:15:00 2026
X-Mozil…” into “Text (for random bytes: how many, such …”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “.thunderbird/ab12cd34.default-release/M…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “.thunderbird/ab12cd34.default-release/M…” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

**The screen it ended on**, after: type “when do I see the dentist” into “Search files by meaning”

<img src="final.png" width="512" alt="a message in Thunderbird is found: the final screen">
