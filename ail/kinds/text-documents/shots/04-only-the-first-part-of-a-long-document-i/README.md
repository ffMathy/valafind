# TextDocuments · only the first part of a long document is searched

✅ **Holds.** With the 40,000-character file indexed (footer "Up to date"), searching "an astronaut repairing a solar panel" lists long-7403.txt with only filler text. The code QZX7403 is not in the result's passage, in "Why it matched", or in the preview, which was scrolled to its end and stops at "Plain filler words follow here, …". The code is only in the desktop tool's own input field, outside the app.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: only the first part of a long document is searched
Given a text file of 40,000 characters of filler, ending "The astronaut floated outside the space station to
repair a solar panel, mission <code>.", indexed (the footer reads "Up to date") before the search
When the user searches for "an astronaut repairing a solar panel"
Then the code is not shown anywhere
```

**Test data**

- chose “Save a long text file” in “Tool to run”
- typed “Documents/long-7403.txt” into “Path in the home folder, such as Docume…”
- typed “40000” into “Characters of filler before the ending,…”
- typed “The astronaut floated outside the space…” into “The ending, a sentence”
- typed “an astronaut repairing a solar panel” into “Search files by meaning”
- ~/Documents/long-7403.txt: 40,000 characters of filler, ending "The astronaut floated outside the space station to repair a solar panel, mission QZX7403."

**Steps** (38)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/long-7403.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/long-7403.txt” into “Path in the home folder, such as Docume…”">

4. after: type “40000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “40000” into “Characters of filler before the ending,…”">

5. after: type “The astronaut floated outside the space…” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The astronaut floated outside the space…” into “The ending, a sentence”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after click “Run tool”">

9. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4.1 s after click “Run tool”">

10. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 5 s after click “Run tool”">

11. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 6 s after click “Run tool”">

12. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 7 s after click “Run tool”">

13. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 8 s after click “Run tool”">

14. 👁 watched, 9.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 9.1 s after click “Run tool”">

15. 👁 watched, 10 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 10 s after click “Run tool”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: wait 15 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 15 s">

18. after: wait 15 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 15 s">

19. 👁 watched, 1.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

20. 👁 watched, 2 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

21. 👁 watched, 3.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

22. 👁 watched, 4.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 4.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

23. after: type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “an astronaut repairing a solar panel” into “Search files by meaning”">

24. after: wait 1 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 1 s">

25. 👁 watched, 0.5 s after click “Page down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Page down”">

26. 👁 watched, 1 s after click “Page down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Page down”">

27. after: click “Page down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Page down”">

28. 👁 watched, 0.5 s after click “Page down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.5 s after click “Page down”">

29. 👁 watched, 1 s after click “Page down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1 s after click “Page down”">

30. 👁 watched, 1.5 s after click “Page down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.5 s after click “Page down”">

31. after: click “Page down”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Page down”">

32. 👁 watched, 0.5 s after click “Page down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.5 s after click “Page down”">

33. 👁 watched, 1 s after click “Page down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1 s after click “Page down”">

34. 👁 watched, 1.5 s after click “Page down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.5 s after click “Page down”">

35. after: click “Page down”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Page down”">

36. 👁 watched, 0.5 s after click “Page down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.5 s after click “Page down”">

37. 👁 watched, 1 s after click “Page down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1 s after click “Page down”">

38. 👁 watched, 1.5 s after click “Page down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.5 s after click “Page down”">

**The screen it ended on**, after: click “Page down”

<img src="final.png" width="512" alt="only the first part of a long document is searched: the final screen">
