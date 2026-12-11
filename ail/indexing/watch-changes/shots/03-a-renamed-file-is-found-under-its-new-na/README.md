# WatchChanges · a renamed file is found under its new name only

✅ **Holds.** After renaming before-r7k2.txt to after-r7k2.txt and leaving the search box empty for 60 s, searching "volcano eruption" shows "1 result": after-r7k2.txt under ~/Inbox/r7k2 with the volcano excerpt. before-r7k2.txt is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a renamed file is found under its new name only
Given "Inbox/<id>/before-<id>.txt" about a volcano eruption is listed when searching for it
When the user renames it to "after-<id>.txt" and leaves the search box empty for a minute
Then searching for "volcano eruption" lists "after-<id>.txt" and no longer "before-<id>.txt"
```

**Test data**

- typed “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”
- typed “A volcano eruption sent lava and ash do…” into “Contents”
- typed “volcano eruption” into “Search files by meaning”
- typed “volcano eruptions” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”
- typed “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”
- a text file ~/Inbox/r7k2/before-r7k2.txt about a volcano eruption, listed for "volcano eruptions", then renamed to ~/Inbox/r7k2/after-r7k2.txt

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A volcano eruption sent lava and ash do…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A volcano eruption sent lava and ash do…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “volcano eruption” into “Search files by meaning”">

6. after: wait 5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 5 s">

7. 👁 watched, 1.1 s after type “volcano eruptions” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after type “volcano eruptions” into “Search files by meaning”">

8. 👁 watched, 2.1 s after type “volcano eruptions” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after type “volcano eruptions” into “Search files by meaning”">

9. 👁 watched, 3.1 s after type “volcano eruptions” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after type “volcano eruptions” into “Search files by meaning”">

10. 👁 watched, choose “Rename a file” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, choose “Rename a file” in “Tool to run”">

11. after: type “volcano eruptions” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “volcano eruptions” into “Search files by meaning”">

12. after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”">

13. after: type “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “” into “Search files by meaning”">

16. after: press Control+a on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Control+a on “Search files by meaning”">

17. after: press Backspace on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Backspace on “Search files by meaning”">

18. after: press Backspace on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: press Backspace on “Search files by meaning”">

19. after: wait 60 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 60 s">

20. 👁 watched, 1.1 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after type “volcano eruption” into “Search files by meaning”">

21. 👁 watched, 2.1 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.1 s after type “volcano eruption” into “Search files by meaning”">

22. 👁 watched, 3.1 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3.1 s after type “volcano eruption” into “Search files by meaning”">

23. 👁 watched, 4.1 s after type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 4.1 s after type “volcano eruption” into “Search files by meaning”">

**The screen it ended on**, after: type “volcano eruption” into “Search files by meaning”

<img src="final.png" width="512" alt="a renamed file is found under its new name only: the final screen">
