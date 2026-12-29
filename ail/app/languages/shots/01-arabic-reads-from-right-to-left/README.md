# Languages · Arabic reads from right to left

✅ **Holds.** With the system language Arabic, the launcher opened with Arabic texts laid out right to left: close and menu buttons on the left, the settings button on the right, and the filters starting from the right with "الكل". The settings window opened from it is titled "إعدادات Valafind", with its labels on the right (such as "الحد الأقصى للمعالج") and its controls on the left ("إعادة تعيين", "إزالة", the battery switch).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Arabic reads from right to left
Given the system's language is Arabic
When Valafind starts and its launcher opens
Then its texts are in Arabic, laid out from right to left: the close and menu buttons on the left, the settings
button on the right, the filters starting from the right with "الكل"
And the settings window is titled "إعدادات Valafind", its labels on the right and its controls on the left
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “with the system language Arabic” into “How it starts: as normal, without the m…”
- Valafind restarted with the system language Arabic (ar_SA)

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “with the system language Arabic” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “with the system language Arabic” into “How it starts: as normal, without the m…”">

4. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.5 s after click “Run tool”">

5. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 3 s after click “Run tool”">

6. 👁 watched, 4.5 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 4.5 s after click “Run tool”">

7. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 6 s after click “Run tool”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Tray icon”">

10. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Tray icon”">

11. 👁 watched, click “حالة الفهرس والتفضيلات”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, click “حالة الفهرس والتفضيلات”">

12. 👁 watched, 1 s after click “حالة الفهرس والتفضيلات”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “حالة الفهرس والتفضيلات”">

13. 👁 watched, 2 s after click “حالة الفهرس والتفضيلات”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “حالة الفهرس والتفضيلات”">

14. 👁 watched, 3 s after click “حالة الفهرس والتفضيلات”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after click “حالة الفهرس والتفضيلات”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="Arabic reads from right to left: the final screen">
