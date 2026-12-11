# IndexPanel · the panel gives way to "Up to date"

✅ **Holds.** While note-02 was being indexed the Index panel showed, reading "1 of 2". After the last file was done the panel is gone: no "Index" header, phase tabs or meters remain above the filter chips. The footer reads "Up to date", as the accessibility tree confirms.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the panel gives way to "Up to date"
Given the panel shows while files are indexed
When the last file is done
Then the panel is gone and the footer reads "Up to date"
```

**Test data**

- typed “Documents/notes/note-01.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: discussed the lease depo…” into “Contents”
- typed “Documents/notes/note-02.txt” into “Path in the home folder, such as Docume…”
- ~/Documents/notes/note-01.txt saved (meeting notes about the lease deposit)
- ~/Documents/notes/note-02.txt saved (same contents), saved while indexing to keep the panel showing

**Steps** (24)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/notes/note-01.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/notes/note-01.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Meeting notes: discussed the lease depo…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Meeting notes: discussed the lease depo…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/notes/note-02.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/notes/note-02.txt” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 3.1 s after click “Run tool”">

9. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 4.1 s after click “Run tool”">

10. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 5.1 s after click “Run tool”">

11. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 6.1 s after click “Run tool”">

12. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 7.1 s after click “Run tool”">

13. 👁 watched, 8.1 s after click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 8.1 s after click “Run tool”">

14. before: wait 1 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1 s">

15. 👁 watched, 1 s after wait 1 s<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 1 s after wait 1 s">

16. 👁 watched, 2 s after wait 1 s<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 2 s after wait 1 s">

17. 👁 watched, 3.1 s after wait 1 s<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 3.1 s after wait 1 s">

18. 👁 watched, 4 s after wait 1 s<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 4 s after wait 1 s">

19. 👁 watched, 5 s after wait 1 s<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 5 s after wait 1 s">

20. 👁 watched, 6 s after wait 1 s<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 6 s after wait 1 s">

21. 👁 watched, 7 s after wait 1 s<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 7 s after wait 1 s">

22. 👁 watched, 8.1 s after wait 1 s<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 8.1 s after wait 1 s">

23. 👁 watched, 9 s after wait 1 s<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 9 s after wait 1 s">

24. 👁 watched, 10.1 s after wait 1 s<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 10.1 s after wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the panel gives way to &quot;Up to date&quot;: the final screen">
