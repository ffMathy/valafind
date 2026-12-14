# UiFlavours · the Linux design

✅ **Holds.** On this Linux machine the launcher first opened as a GNOME-style window covering most of the desktop. Its grey header bar has a settings button ("Index status and preferences") on the left. The search entry sits in the middle with the "Ctrl+Alt+Space" badge, followed by a menu button ("Main menu") and a round close button. "Best matches by meaning" heads the white results card. The filter pills (All … Images) and "Any time" are at the bottom. The foot shows "Up to date" and, in lower case, "↑↓ navigate", "↵ open", "Ctrl+↵ show in Files" and "Tab preview".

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

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="512" alt="the Linux design: the final screen">
