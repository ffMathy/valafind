# ActOnResult · a click chooses a result, a double click opens it

✅ **Holds.** With three results for "growing tomatoes", one click on the third (garden-3.txt) highlighted it and the details pane showed garden-3.txt with its match 0.77 and preview. After the double click, the desktop shows "Opened by the app: /home/user/valafind/.ail/desktop/1/state/home/Documents/garden-3.txt" and the Valafind window is gone, so the launcher closed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a click chooses a result, a double click opens it
Given three results
When the user clicks the third
Then it is chosen and the details pane shows it
When the user double-clicks it
Then it is opened and the launcher closes
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/garden-1.txt” into “Path in the home folder, such as Docume…”
- typed “Growing tomatoes in the garden: water t…” into “Contents”
- typed “Documents/garden-2.txt” into “Path in the home folder, such as Docume…”
- typed “Tomato seedlings grow best in a sunny g…” into “Contents”
- typed “Documents/garden-3.txt” into “Path in the home folder, such as Docume…”
- typed “Harvest ripe tomatoes from the garden i…” into “Contents”
- typed “growing tomatoes” into “Search files by meaning”
- ~/Documents/garden-1.txt: a sentence about growing tomatoes in the garden and watering the plants
- ~/Documents/garden-2.txt: a sentence about tomato seedlings growing best in a sunny garden bed
- ~/Documents/garden-3.txt: "Harvest ripe tomatoes from the garden in late summer and prune the growing vines every week."
- the search "growing tomatoes", which gave three results with garden-3.txt third

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/garden-1.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/garden-1.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Growing tomatoes in the garden: water t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Growing tomatoes in the garden: water t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/garden-2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/garden-2.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Tomato seedlings grow best in a sunny g…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Tomato seedlings grow best in a sunny g…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Documents/garden-3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Documents/garden-3.txt” into “Path in the home folder, such as Docume…”">

12. after: type “Harvest ripe tomatoes from the garden i…” into “Contents”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Harvest ripe tomatoes from the garden i…” into “Contents”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “growing tomatoes” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “growing tomatoes” into “Search files by meaning”">

15. after: wait 3 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 3 s">

16. after: click “garden-3.txt”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “garden-3.txt”">

17. after: click “Double-click the next click”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Double-click the next click”">

18. 👁 watched, 0.6 s after click “garden-3.txt”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “garden-3.txt”">

19. 👁 watched, 1.1 s after click “garden-3.txt”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.1 s after click “garden-3.txt”">

20. 👁 watched, 1.5 s after click “garden-3.txt”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “garden-3.txt”">

21. 👁 watched, 2 s after click “garden-3.txt”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after click “garden-3.txt”">

22. 👁 watched, 2.5 s after click “garden-3.txt”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.5 s after click “garden-3.txt”">

23. 👁 watched, 3 s after click “garden-3.txt”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3 s after click “garden-3.txt”">

24. 👁 watched, 3.5 s after click “garden-3.txt”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3.5 s after click “garden-3.txt”">

25. 👁 watched, 4 s after click “garden-3.txt”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4 s after click “garden-3.txt”">

26. 👁 watched, 4.5 s after click “garden-3.txt”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 4.5 s after click “garden-3.txt”">

27. 👁 watched, 5 s after click “garden-3.txt”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 5 s after click “garden-3.txt”">

**The screen it ended on**, after: click “garden-3.txt”

<img src="final.png" width="512" alt="a click chooses a result, a double click opens it: the final screen">
