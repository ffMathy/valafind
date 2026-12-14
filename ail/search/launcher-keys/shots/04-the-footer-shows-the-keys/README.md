# LauncherKeys · the footer shows the keys

✅ **Holds.** With the launcher open, the footer reads "↑↓ navigate", "↵ open", "Ctrl+↵ show in Files" and "Tab preview" (bottom right of the window, next to "Up to date"), as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the footer shows the keys
When the launcher is open
Then the footer reads "↑↓ navigate", "↵ open", "Ctrl+↵ show in Files" and "Tab preview"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="512" alt="the footer shows the keys: the final screen">
