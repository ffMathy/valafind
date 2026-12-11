# Languages · Arabic reads from right to left

✅ **Holds.** After restarting with LANG=ar_SA, the launcher's texts were in Arabic and mirrored. The close ("إغلاق") and menu ("القائمة الرئيسية") buttons sat on the left and the settings button ("حالة الفهرس والتفضيلات") on the right. The filters ran from the right starting with "الكل". The settings window it opened is titled "إعدادات Valafind". Its labels ("اختصار عام", "المجلدات المفهرسة", "الحد الأقصى للمعالج" …) are on the right, and its controls ("إعادة تعيين", "إزالة", "إضافة مجلد…", the slider values) are on the left.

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

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “with the system language Arabic” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “with the system language Arabic” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tray icon”">

**The screen it ended on**, after: click “حالة الفهرس والتفضيلات”

<img src="final.png" width="512" alt="Arabic reads from right to left: the final screen">
