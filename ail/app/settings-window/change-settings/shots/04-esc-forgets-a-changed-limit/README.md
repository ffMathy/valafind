# ChangeSettings · Esc forgets a changed limit

✅ **Holds.** I stepped Maximum CPU up from 30% with ArrowRight (30→35→40%; the keys landed one press late, so the window may already have shown 45% by then) and pressed Esc. The settings window closed. Reopening it from 'Index status and preferences' now shows Maximum CPU reading "30%" (slider value 30), so the change was forgotten.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Esc forgets a changed limit
When the user moves Maximum CPU two steps up, to 40%, and presses Esc
Then the window closes
And when the settings open again, Maximum CPU reads 30%
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Maximum CPU percent”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Maximum CPU percent”">

4. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum CPU percent”">

5. after: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press ArrowLeft on “Maximum CPU percent”">

6. after: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press ArrowLeft on “Maximum CPU percent”">

7. after: press Escape on “Maximum CPU percent”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Escape on “Maximum CPU percent”">

8. after: wait 1 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1 s">

9. after: wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1.5 s">

10. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press ArrowRight on “Maximum CPU percent”">

11. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press ArrowRight on “Maximum CPU percent”">

12. after: press Escape on “Maximum CPU percent”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Escape on “Maximum CPU percent”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. after: wait 1 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1 s">

15. after: click “Index status and preferences”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Index status and preferences”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Esc forgets a changed limit: the final screen">
