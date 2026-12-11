# UiFlavours · the Linux design

✅ **Holds.** After restarting Valafind as normal (no VALAFIND_UI) and opening the launcher with Ctrl+Alt+Space, a GNOME-style window fills most of the screen. Its grey header bar has a settings button on the left ("Index status and preferences"). In the middle is the search entry showing "Describe what you are looking for", with the shortcut "Ctrl+Alt+Space" in a badge. On the right are a menu button ("Main menu") and a round close button. "Best matches by meaning" heads the white results card. The filters (All, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images) and "Any time" sit at the bottom. The foot shows "Up to date" and "↑↓ navigate", "↵ open", "Ctrl+↵ show in Files", "Tab preview" in lower case.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Linux design
Given Valafind runs on Linux without VALAFIND_UI
When the launcher opens for the first time
Then a GNOME-style window fills most of the screen: a header bar with a settings button, the search entry in the
middle with the shortcut in a badge, a menu button and a round close button
And "Best matches by meaning" heads the results, the filters sit at the bottom
And the foot shows "Up to date" and "navigate", "open", "show in Files" and "preview" in lower case
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as normal” into “How it starts: as normal, without the m…”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “as normal” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 3 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 3 s">

6. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the Linux design: the final screen">
