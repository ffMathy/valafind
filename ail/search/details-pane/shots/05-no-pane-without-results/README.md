# DetailsPane · no pane without results

✅ **Holds.** The launcher shows the hint "Search your files by meaning" in a white card that spans the full width of the window, from the left margin to the right. There is no details pane, and no Match bar, "Open" or "Copy Path" button anywhere on screen.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no pane without results
When the hint or "No matching files" is shown
Then there is no pane, and the list fills the width
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="512" alt="no pane without results: the final screen">
