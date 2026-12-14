# UiFlavours · the Windows design

✅ **Holds.** After restarting with VALAFIND_UI=windows, opening the launcher shows a wide bar in the upper part of the screen. It has a blue tile with the magnifier, the placeholder "Search files by meaning" and a gear button ("Valafind settings"). The chips All, Documents, PDFs, Spreadsheets, Slides, Mail, Code and Images, with "Any time", sit under the underlined search line. The foot shows keycaps (↑ ↓, ↵, Ctrl ↵, Tab) for "Navigate", "Open", "Show in folder" and "Preview", and "Up to date".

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
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “with the Windows design” into “How it starts: as normal, without the m…”
- Valafind restarted with VALAFIND_UI=windows (the Windows design)

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

4. after: type “with the Windows design” into “How it starts: as normal, without the m…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “with the Windows design” into “How it starts: as normal, without the m…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="the Windows design: the final screen">
