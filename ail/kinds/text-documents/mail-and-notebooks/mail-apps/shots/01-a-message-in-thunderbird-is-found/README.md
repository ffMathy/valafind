# MailApps · a message in Thunderbird is found

✅ **Holds.** After searching "when do I see the dentist", the list shows "Inbox" (~/.thunderbird/abcd1234.default-release/Mail/Local Folders), and its passage reads "Subject: Dentist appointment … Your teeth cleaning QX7431 is booked for Tuesday at nine.", which holds the code. The full passage is visible under "Why it matched" in the details pane.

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
- typed “From - Mon Dec 28 09:00:00 2026
X-Mozil…” into “Contents”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”
- typed “when do I see the dentist” into “Search files by meaning”
- a Thunderbird Inbox mail folder at ~/.thunderbird/abcd1234.default-release/Mail/Local Folders/Inbox with one message, "Dentist appointment", from Smile Clinic to Ada, saying "Your teeth cleaning QX7431 is booked for Tuesday at nine."

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “From - Mon Dec 28 09:00:00 2026
X-Mozil…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “From - Mon Dec 28 09:00:00 2026
X-Mozil…” into “Contents”">

5. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

**The screen it ended on**, after: type “when do I see the dentist” into “Search files by meaning”

<img src="final.png" width="512" alt="a message in Thunderbird is found: the final screen">
