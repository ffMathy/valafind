# SearchFiles · a weak match highlights the words of the question

✅ **Holds.** Searching "pineapple" lists farm.txt (score 0.69, 1 result). Under "Why it matched" the excerpt ends "…The pineapple harvest failed in June because of the frost." Only the word "pineapple" has the light-blue highlight. The surrounding words ("The", "harvest failed in June…") and the filler text are plain.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a weak match highlights the words of the question
Given a long file "farm.txt" about the weather, with one sentence "The pineapple harvest failed in June because of the frost."
When the user searches for "pineapple"
Then the word "pineapple" is highlighted, and the words around it are not
```

**Test data**

- chose “Save a long text file” in “Tool to run”
- typed “Documents/farm.txt” into “Path in the home folder, such as Docume…”
- typed “4000” into “Characters of filler before the ending,…”
- typed “The pineapple harvest failed in June be…” into “The ending, a sentence”
- typed “pineapple” into “Search files by meaning”
- chose “Restart Valafind” in “Tool to run”
- typed “ctrl+space” into “Keys to hold, such as ctrl+v”
- typed “as normal” into “How it starts: as normal, without the m…”
- ~/Documents/farm.txt: 4000 characters of filler text, ending with "The pineapple harvest failed in June because of the frost."

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

4. after: type “4000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “4000” into “Characters of filler before the ending,…”">

5. after: type “The pineapple harvest failed in June be…” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The pineapple harvest failed in June be…” into “The ending, a sentence”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”">

8. 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”">

9. 👁 watched, wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, wait 5 s">

10. after: type “pineapple” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “pineapple” into “Search files by meaning”">

11. after: wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 5 s">

12. after: wait 10 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 10 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: wait 20 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 20 s">

15. after: wait 30 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 30 s">

16. after: wait 30 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 30 s">

17. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “Restart Valafind” in “Tool to run”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: wait 5 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 5 s">

20. after: type “ctrl+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+space” into “Keys to hold, such as ctrl+v”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: wait 3 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 3 s">

23. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “as normal” into “How it starts: as normal, without the m…”">

24. after: click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Run tool”">

25. after: wait 5 s<br>
   <img src="step-25.png" width="512" alt="step 25: after: wait 5 s">

26. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after click “Tap”">

27. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after click “Tap”">

28. 👁 watched, click “Tray icon”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, click “Tray icon”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: wait 3 s<br>
   <img src="step-30.png" width="512" alt="step 30: after: wait 3 s">

31. 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”">

32. 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”">

33. 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”">

**The screen it ended on**, after: type “pineapple” into “Search files by meaning”

<img src="final.png" width="512" alt="a weak match highlights the words of the question: the final screen">
