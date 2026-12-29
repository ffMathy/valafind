# AppShell · the first start shows the launcher, then the shortcut hides and shows it

✅ **Holds.** On a first start with an empty data folder the launcher was shown with the search box named "Search files by meaning", showing "Describe what you are looking for", and Valafind's icon was in the tray. After the first Ctrl+Alt+Space the launcher was gone and the tray icon stayed. After the second Ctrl+Alt+Space the launcher is shown again, with the tray icon still there.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the first start shows the launcher, then the shortcut hides and shows it
Given Valafind starts for the first time, with no settings saved
Then the launcher is shown with the search box named "Search files by meaning" (it shows "Describe what you are
looking for" until something is typed), and the tray holds Valafind's icon
When the user presses Ctrl+Alt+Space
Then the launcher is gone and the icon stays in the tray
When the user presses Ctrl+Alt+Space again
Then the launcher is shown again
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as on its first start” into “How it starts: as normal, without the m…”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- Valafind restarted as on its first start, with an empty data folder and no settings saved

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “as on its first start” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “as on its first start” into “How it starts: as normal, without the m…”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after click “Run tool”">

6. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Run tool”">

7. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4 s after click “Run tool”">

8. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 5.1 s after click “Run tool”">

9. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 6 s after click “Run tool”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Tap”">

13. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Tap”">

14. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Tap”">

15. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Tap”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Tap”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Tap”">

20. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the first start shows the launcher, then the shortcut hides and shows it: the final screen">
