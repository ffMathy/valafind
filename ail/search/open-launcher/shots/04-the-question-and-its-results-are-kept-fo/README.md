# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** I searched 'lease deposit returned' (1 result, lease-deposit.txt chosen, 0.86), pressed Esc and the launcher closed, then pressed Ctrl+Alt+Space. It reopened with 'lease deposit returned' selected and lease-deposit.txt still the chosen result. Typing 't' then replaced the question: the search box shows only 't' and the result was searched again (score 0.63, '1 result · 604 ms'). The accessibility tree still lists the old text, which I read as stale, since the screen and the new score both show the replacement.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the question and its results are kept for the next time
Given the user searched for something and closed the launcher with Esc
When the user presses Ctrl+Alt+Space
Then the launcher shows the same question, selected, and the same results with the same one chosen
And typing replaces the question
```

**Test data**

- typed “lease deposit” into “Search files by meaning”
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The lease deposit of 1200 euros is retu…” into “Contents”
- typed “lease deposit returned” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “t” into “Keys to hold, such as ctrl+v”
- a text file ~/Documents/lease-deposit.txt reading "The lease deposit of 1200 euros is returned when the tenant moves out and the flat is inspected."

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “lease deposit” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

5. after: type “The lease deposit of 1200 euros is retu…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The lease deposit of 1200 euros is retu…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 8 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 8 s">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “lease deposit” into “Search files by meaning”">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 20 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 20 s">

13. after: wait 30 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 30 s">

14. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “lease deposit” into “Search files by meaning”">

15. after: wait 30 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 30 s">

16. after: click “Index status and preferences”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Index status and preferences”">

17. after: press Escape on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Escape on “Search files by meaning”">

18. after: click “Cancel”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Cancel”">

19. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: wait 1.5 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 1.5 s">

22. after: wait 1 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 1 s">

23. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.6 s after click “Tap”">

24. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Tap”">

25. 👁 watched, type “t” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, type “t” into “Keys to hold, such as ctrl+v”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
