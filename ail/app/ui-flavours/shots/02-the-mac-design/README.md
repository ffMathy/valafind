# UiFlavours · the Mac design

✅ **Holds.** After restarting Valafind with VALAFIND_UI=mac and opening it from the tray icon, a floating rounded panel sits near the top of the screen. It shows a large borderless "Describe what you are looking for" search line, with the filter chips (All in blue, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images) and "Any time" under it. The welcome says "Summon Valafind from anywhere with ⌃⌥Space." The foot shows "⌃⌥Space" too. The foot has "Up to date" on the left (leading) side and "↑↓ Navigate", "↵ Open" and "⌘↵ Reveal" on the right.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Mac design
Given Valafind runs on Linux with VALAFIND_UI set to mac
When the launcher opens for the first time
Then a floating panel near the top shows a large "Describe what you are looking for" with the filters under it
And the shortcut is written the Mac way, "⌃⌥Space", in the welcome and in the foot
And the foot shows "Up to date" on the leading side and "Navigate", "Open" and "Reveal" on the other
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- chose “Restart Valafind” in “Tool to run”
- typed “with the Mac design” into “How it starts: as normal, without the m…”

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Restart Valafind” in “Tool to run”">

4. after: type “with the Mac design” into “How it starts: as normal, without the m…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “with the Mac design” into “How it starts: as normal, without the m…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="the Mac design: the final screen">
