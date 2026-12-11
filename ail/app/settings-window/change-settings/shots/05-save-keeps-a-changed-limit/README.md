# ChangeSettings · Save keeps a changed limit

✅ **Holds.** After saving Maximum disk busy at 35% and reopening the settings, it reads "35%" (slider value 35). The path differed from the When: an earlier Save stored 40%, and I stepped down one to 35% before the final Save.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Save keeps a changed limit
When the user moves Maximum disk busy two steps up, to 35%, and clicks "Save"
Then when the settings open again, Maximum disk busy reads 35%
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- Maximum disk busy saved at 35% (an earlier save had stored 40%, which also persisted)

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Maximum disk busy percent”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Maximum disk busy percent”">

4. after: press ArrowRight on “Maximum disk busy percent”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum disk busy percent”">

5. after: click “Cancel”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Cancel”">

6. after: wait 1 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1 s">

7. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1.5 s">

10. after: click “Index status and preferences”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Index status and preferences”">

11. after: wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1.5 s">

12. after: press ArrowUp on “Maximum disk busy percent”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press ArrowUp on “Maximum disk busy percent”">

13. after: press ArrowUp on “Maximum disk busy percent”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press ArrowUp on “Maximum disk busy percent”">

14. after: click “Save”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Save”">

15. after: wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 1.5 s">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 1.5 s">

18. after: click “Index status and preferences”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Index status and preferences”">

19. after: wait 1.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 1.5 s">

20. after: wait 1 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 1 s">

21. after: wait 1.5 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 1.5 s">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: wait 1.5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 1.5 s">

24. after: click “Index status and preferences”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Index status and preferences”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Save keeps a changed limit: the final screen">
