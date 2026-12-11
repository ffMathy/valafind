# LauncherMessages · a search on the way from the hint

✅ **Holds.** With two files indexed and the hint shown, typing the question changed the hint's title to "Searching…" while the first search was running. It stayed that way until the results came ("2 results · 542 ms", lease-notes.txt at 0.85, tractor-parts.txt at 0.58), which replaced it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search on the way from the hint
Given a few files are indexed, so a search reads the question with the model and takes a moment
And the hint is shown
When the user types and the first search has not answered yet
Then the hint's title reads "Searching…" until the results come
```

**Test data**

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the flat lease: we negotiated …” into “Contents”
- typed “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”
- typed “Line 1 lists tractor parts for the work…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- ~/Documents/lease-notes.txt with a note about negotiating the flat lease deposit
- ~/Documents/tractor-parts.txt listing tractor parts for the workshop

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the flat lease: we negotiated …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the flat lease: we negotiated …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Line 1 lists tractor parts for the work…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Line 1 lists tractor parts for the work…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

13. 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

14. 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

15. 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

16. 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

17. 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

18. 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

19. 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

20. 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

21. 👁 watched, 2.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

22. 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

23. 👁 watched, wait 4 s<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, wait 4 s">

24. 👁 watched, 0.6 s after wait 4 s<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.6 s after wait 4 s">

25. 👁 watched, 1.1 s after wait 4 s<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.1 s after wait 4 s">

26. 👁 watched, 1.6 s after wait 4 s<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after wait 4 s">

27. 👁 watched, 2.1 s after wait 4 s<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.1 s after wait 4 s">

28. 👁 watched, 2.6 s after wait 4 s<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.6 s after wait 4 s">

29. 👁 watched, 3 s after wait 4 s<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 3 s after wait 4 s">

30. 👁 watched, 3.6 s after wait 4 s<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3.6 s after wait 4 s">

31. 👁 watched, 4.1 s after wait 4 s<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 4.1 s after wait 4 s">

32. 👁 watched, 4.6 s after wait 4 s<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 4.6 s after wait 4 s">

33. 👁 watched, 5.1 s after wait 4 s<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 5.1 s after wait 4 s">

34. 👁 watched, 5.6 s after wait 4 s<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 5.6 s after wait 4 s">

35. 👁 watched, 6.1 s after wait 4 s<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 6.1 s after wait 4 s">

**The screen it ended on**, after: type “the lease where we negotiated the depos…” into “Search files by meaning”

<img src="final.png" width="512" alt="a search on the way from the hint: the final screen">
