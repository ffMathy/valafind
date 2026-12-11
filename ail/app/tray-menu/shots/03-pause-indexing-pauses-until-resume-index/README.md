# TrayMenu · Pause indexing pauses until Resume indexing

✅ **Holds.** After choosing "Pause indexing" from the tray icon's menu, the launcher said "Indexing paused" and "Paused by you", with a "Resume" button. Opening the tray menu again showed "Resume indexing" where "Pause indexing" had been. After choosing it, the launcher no longer says "Indexing paused"; its status line reads "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Pause indexing pauses until Resume indexing
When the user chooses "Pause indexing" in the tray menu
Then the launcher says "Indexing paused" and "Paused by you", with a "Resume" button
And the tray menu now offers "Resume indexing" in its place
When the user chooses "Resume indexing"
Then the launcher no longer says "Indexing paused"
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Right-click the next click”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Right-click the next click”">

3. after: click “Window: xfce4-panel”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Window: xfce4-panel”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: wait 1 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 1 s">

6. after: wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1.5 s">

7. after: click “Right-click the next click”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Right-click the next click”">

8. after: click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tray icon”">

9. after: wait 1 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1 s">

10. after: click “Resume indexing”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Resume indexing”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="Pause indexing pauses until Resume indexing: the final screen">
