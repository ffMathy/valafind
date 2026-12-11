# AppShell · the first start shows the launcher, then the shortcut hides and shows it

❌ **Does not hold.** The show and hide steps hold: the first start opened the launcher, the first Ctrl+Alt+Space hid it with the tray icon staying, and the second tap brought it back. But the search box doesn't read "Search files by meaning" as the first Then states. Its placeholder is "Describe what you are looking for", and the nearest text is the welcome heading "Search your files by meaning". Neither is the stated text, and the page's accessibility tree doesn't expose the box's accessible name to confirm otherwise.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the first start shows the launcher, then the shortcut hides and shows it
Given Valafind starts for the first time, with no settings saved
Then the launcher is shown with the search box "Search files by meaning", and the tray holds Valafind's icon
When the user presses Ctrl+Alt+Space
Then the launcher is gone and the icon stays in the tray
When the user presses Ctrl+Alt+Space again
Then the launcher is shown again
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as on its first start” into “How it starts: as normal, without the m…”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “as on its first start” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “as on its first start” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 3 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 3 s">

6. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the first start shows the launcher, then the shortcut hides and shows it: the final screen">
