# Languages · a language picked in the settings waits for the next start

✅ **Holds.** Under Settings &gt; General &gt; Language I picked "Deutsch". The hint "Takes effect the next time Valafind starts." was shown, and I clicked Save. The settings window stayed in English after Save. I then reopened the running launcher with `valafind --toggle`, which is not a restart. It is still in English: "Describe what you are looking for", "Best matches by meaning", filters "All", "Documents", "PDFs", status "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a language picked in the settings waits for the next start
Given Valafind shows English
When the user picks "Deutsch" and saves
Then the open windows stay in English, the hint having said "Takes effect the next time Valafind starts."
```

**Test data**

- chose “Deutsch” in “Language”
- typed “alt+space” into “Keys to hold, such as ctrl+v”
- typed “ctrl+space” into “Keys to hold, such as ctrl+v”
- chose “Run Valafind from a terminal” in “Tool to run”
- typed “--toggle” into “Options, such as --toggle”
- Language set to "Deutsch" in Settings &gt; General and saved, without restarting Valafind

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: wait 1.5 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1.5 s">

4. after: scroll to “Pause indexing on battery power”<br>
   <img src="step-04.png" width="512" alt="step 4: after: scroll to “Pause indexing on battery power”">

5. after: choose “Deutsch” in “Language”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Deutsch” in “Language”">

6. after: click “Deutsch”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Deutsch”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. after: type “alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “alt+space” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: type “ctrl+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+space” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1.5 s">

13. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Run Valafind from a terminal” in “Tool to run”">

14. after: type “--toggle” into “Options, such as --toggle”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “--toggle” into “Options, such as --toggle”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a language picked in the settings waits for the next start: the final screen">
