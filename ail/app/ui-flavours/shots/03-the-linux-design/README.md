# UiFlavours · the Linux design

✅ **Holds.** After restarting without VALAFIND_UI, the launcher shows a GNOME-style window filling most of the desktop. Its grey header bar has a settings button ("Index status and preferences") on the left. The search entry sits in the middle with a "Ctrl+Alt+Space" badge, followed by a menu button ("Main menu") and a round close button. "Best matches by meaning" heads the results card, and the filter pills (All…Images, "Any time") sit at the bottom. The foot shows "Up to date" and "↑↓ navigate", "↵ open", "Ctrl+↵ show in Files", "Tab preview", all in lower case.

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

**Steps** (3)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “as normal” into “How it starts: as normal, without the m…”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the Linux design: the final screen">
