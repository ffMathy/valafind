# Languages · Arabic reads from right to left

✅ **Holds.** After restarting with the system language Arabic (LANG=ar_SA.UTF-8), the launcher showed Arabic texts laid out right to left. The close and menu buttons were on the left, the settings button on the right, and the filters started from the right with "الكل". The settings window opened from the launcher is titled "إعدادات Valafind". Its labels (اختصار عام, المجلدات المفهرسة, الحد الأقصى للمعالج…) are on the right. Its controls (إعادة تعيين, إزالة, إضافة مجلد…, the percentages, حفظ/إلغاء) are on the left.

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

- chose “Run Valafind from a terminal” in “Tool to run”
- typed “LANG=ar_EG.UTF-8 LANGUAGE=ar” into “Options, such as --toggle”
- chose “Restart Valafind” in “Tool to run”
- typed “with the system language Arabic” into “How it starts: as normal, without the m…”

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: type “LANG=ar_EG.UTF-8 LANGUAGE=ar” into “Options, such as --toggle”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “LANG=ar_EG.UTF-8 LANGUAGE=ar” into “Options, such as --toggle”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after click “Run tool”">

6. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Run tool”">

7. 👁 watched, choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, choose “Restart Valafind” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “with the system language Arabic” into “How it starts: as normal, without the m…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “with the system language Arabic” into “How it starts: as normal, without the m…”">

10. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Run tool”">

11. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Run tool”">

12. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after click “Run tool”">

13. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 4 s after click “Run tool”">

14. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 5 s after click “Run tool”">

15. 👁 watched, click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, click “Tray icon”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 1.5 s">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Arabic reads from right to left: the final screen">
