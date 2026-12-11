# UiFlavours · the Windows design

✅ **Holds.** After restarting Valafind with VALAFIND_UI=windows as on its first start, the launcher opened as a wide bar in the upper part of the screen. It has a blue tile with the magnifier, the placeholder "Search files by meaning" and a gear ("Valafind settings"). Under the accent-underlined search line sit the filters (All, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images) and "Any time". The foot shows keycaps ↑ ↓ "Navigate", ↵ "Open", Ctrl ↵ "Show in folder", Tab "Preview", and "Up to date".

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
- typed “VALAFIND_UI=windows” into “Options, such as --toggle”
- chose “Restart Valafind” in “Tool to run”
- typed “with the Windows design, as on its firs…” into “How it starts: as normal, without the m…”
- Valafind restarted with VALAFIND_UI=windows, as on its first start

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Run Valafind from a terminal” in “Tool to run”">

2. before: type “VALAFIND_UI=windows” into “Options, such as --toggle”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “VALAFIND_UI=windows” into “Options, such as --toggle”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Restart Valafind” in “Tool to run”">

5. before: type “with the Windows design, as on its firs…” into “How it starts: as normal, without the m…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “with the Windows design, as on its firs…” into “How it starts: as normal, without the m…”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 2 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the Windows design: the final screen">
