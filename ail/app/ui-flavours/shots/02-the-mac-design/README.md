# UiFlavours · the Mac design

✅ **Holds.** Started with VALAFIND_UI=mac as on its first start, the launcher opened as a floating panel with a large "Describe what you are looking for" and the filter chips (All to Images) under it. The welcome says "Summon Valafind from anywhere with ⌃⌥Space." and the foot shows "⌃⌥Space". The foot has "Up to date" on the left and "Navigate", "Open" and "Reveal" on the right.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Mac design
Given Valafind runs on Linux with VALAFIND_UI set to mac
When the launcher opens for the first time
Then a floating panel shows a large "Describe what you are looking for" with the filters under it
And the shortcut is written the Mac way, "⌃⌥Space", in the welcome and in the foot
And the foot shows "Up to date" on the leading side and "Navigate", "Open" and "Reveal" on the other
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “with the Mac design” into “How it starts: as normal, without the m…”
- typed “with the Mac design, as on its first st…” into “How it starts: as normal, without the m…”
- Valafind restarted on Linux with VALAFIND_UI=mac, as on its first start with an empty data folder

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “with the Mac design” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “with the Mac design” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

6. after: type “with the Mac design, as on its first st…” into “How it starts: as normal, without the m…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “with the Mac design, as on its first st…” into “How it starts: as normal, without the m…”">

7. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after click “Run tool”">

10. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4.1 s after click “Run tool”">

11. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 5 s after click “Run tool”">

12. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 6 s after click “Run tool”">

13. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 7.1 s after click “Run tool”">

14. 👁 watched, 8.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 8.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the Mac design: the final screen">
