# UiFlavours · the Mac design

✅ **Holds.** After restarting Valafind with VALAFIND_UI=mac as on its first start, I opened the launcher from the tray icon. It is a rounded floating panel near the top of the screen. The search line shows a large "Describe what you are looking for", with the filter chips (All in blue, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images) and "Any time" under it. The welcome says "Summon Valafind from anywhere with ⌃⌥Space." and the foot shows a "⌃⌥Space" keycap. The foot has "Up to date" on the left, and "↑↓ Navigate", "↵ Open" and "⌘↵ Reveal" on the right.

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
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “with the Mac design, as on its first st…” into “How it starts: as normal, without the m…”

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

4. after: type “with the Mac design, as on its first st…” into “How it starts: as normal, without the m…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “with the Mac design, as on its first st…” into “How it starts: as normal, without the m…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="the Mac design: the final screen">
