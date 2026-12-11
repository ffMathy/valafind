# AppShell · the first start shows the launcher, then the shortcut hides and shows it

✅ **Holds.** After a restart as on its first start, the launcher window showed with the textbox "Search files by meaning" and xfce4-panel held the "Tray icon" button. After the first Ctrl+Alt+Space tap the launcher was gone (the desktop was black) and the tray icon stayed. After the second tap the launcher window "Valafind" with the textbox "Search files by meaning" was shown again, from about 1.1 s after the tap.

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

**Steps** (14)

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

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1.5 s">

10. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.6 s after click “Tap”">

11. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Tap”">

12. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Tap”">

13. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Tap”">

14. 👁 watched, 2.6 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the first start shows the launcher, then the shortcut hides and shows it: the final screen">
