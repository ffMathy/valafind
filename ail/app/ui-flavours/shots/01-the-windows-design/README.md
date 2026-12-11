# UiFlavours · the Windows design

✅ **Holds.** After restarting Valafind with VALAFIND_UI=windows, opening the launcher from the tray shows a wide bar in the upper part of the screen. It has a blue tile with the magnifier, the placeholder "Search files by meaning" and a gear ("Valafind settings"). Under the search line's blue underline sit the filter chips (All, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images) and "Any time". The foot shows keycaps for ↑↓ "Navigate", ↵ "Open", Ctrl ↵ "Show in folder" and Tab "Preview", and "Up to date" on the right.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Windows design
Given Valafind runs on Linux with VALAFIND_UI set to windows
When the launcher opens for the first time
Then a wide bar sits in the upper part of the screen with a blue tile holding the magnifier, "Search files by meaning", and a gear
And the filters and "Any time" sit under the search line
And the foot shows keycaps for "Navigate", "Open", "Show in folder" and "Preview", and "Up to date"
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- chose “Restart Valafind” in “Tool to run”
- typed “with the Windows design” into “How it starts: as normal, without the m…”

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Restart Valafind” in “Tool to run”">

4. after: type “with the Windows design” into “How it starts: as normal, without the m…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “with the Windows design” into “How it starts: as normal, without the m…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="the Windows design: the final screen">
