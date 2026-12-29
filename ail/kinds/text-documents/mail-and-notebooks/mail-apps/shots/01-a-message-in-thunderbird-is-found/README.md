# MailApps · a message in Thunderbird is found

✅ **Holds.** Searching "when do I see the dentist" lists "Inbox" (~/.thunderbird/abcd1234.default-release/Mail/Local Folders) as the one result, and its passage under "Why it matched" says "Your teeth cleaning QX7431 is booked for Tuesday at nine.", which holds the code QX7431.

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
- chose “Save a text file” in “Tool to run”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”
- typed “From - Mon Dec 28 09:15:00 2026
X-Mozil…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”
- typed “when do I see the dentist” into “Search files by meaning”
- a Thunderbird Inbox (mbox) at ~/.thunderbird/abcd1234.default-release/Mail/Local Folders/Inbox with one message, "Dentist appointment", from Bright Smile Clinic to Ada Larsen, saying "Your teeth cleaning QX7431 is booked for Tuesday at nine."

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”">

5. after: type “From - Mon Dec 28 09:15:00 2026
X-Mozil…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “From - Mon Dec 28 09:15:00 2026
X-Mozil…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

**The screen it ended on**, after: type “when do I see the dentist” into “Search files by meaning”

<img src="final.png" width="512" alt="a message in Thunderbird is found: the final screen">
