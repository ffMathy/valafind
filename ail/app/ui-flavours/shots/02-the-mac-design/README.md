# UiFlavours · the Mac design

✅ **Holds.** After restarting with VALAFIND_UI=mac, the first opening shows a floating light grey panel whose top edge is about a fifth of the way down the screen, with the search line in the upper quarter (the panel is tall, so its body extends past the middle). It shows a large "Describe what you are looking for" with the filters All to Images and "Any time" under it. The welcome says "Summon Valafind from anywhere with ⌃⌥Space." and the foot also shows "⌃⌥Space". The foot has "Up to date" on the left and "↑↓ Navigate", "↵ Open" and "⌘↵ Reveal" on the right.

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

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “with the Mac design” into “How it starts: as normal, without the m…”
- Valafind restarted on Linux with VALAFIND_UI=mac, using the desktop tool "Restart Valafind" set to "with the Mac design"

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “with the Mac design” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “with the Mac design” into “How it starts: as normal, without the m…”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after click “Run tool”">

6. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Run tool”">

7. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4 s after click “Run tool”">

8. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 5 s after click “Run tool”">

9. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 6 s after click “Run tool”">

10. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 7 s after click “Run tool”">

11. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 8 s after click “Run tool”">

12. 👁 watched, 9 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 9 s after click “Run tool”">

13. 👁 watched, click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Tray icon”">

14. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Tray icon”">

15. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Tray icon”">

16. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Tray icon”">

17. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Tray icon”">

18. 👁 watched, 2.5 s after click “Tray icon”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.5 s after click “Tray icon”">

19. 👁 watched, 3.1 s after click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after click “Tray icon”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the Mac design: the final screen">
