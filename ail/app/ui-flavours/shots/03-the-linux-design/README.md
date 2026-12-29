# UiFlavours · the Linux design

✅ **Holds.** On its first opening the launcher is a GNOME-style window filling most of the screen (about 780 of 1024 px wide and most of the height). Its header bar has a settings button on the left, the search entry "Describe what you are looking for" in the middle with a "Ctrl+Alt+Space" badge, a menu button and a round close button. "Best matches by meaning" heads the results card, and the filters (All, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images) and "Any time" sit at the bottom. The foot shows "Up to date" and, in lower case, "navigate", "open", "show in Files" and "preview".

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
