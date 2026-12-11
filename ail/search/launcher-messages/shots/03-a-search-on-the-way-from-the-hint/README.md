# LauncherMessages · a search on the way from the hint

✅ **Holds.** With the hint shown and the box empty, I typed "notes about the flat deposit". In the screens watched at 2.9 s and 3.1 s, the hint's title reads "Searching…" while the hint body and summon line stay below it. The results then replaced it: lease-notes.txt, "1 result · 1026 ms".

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
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- typed “notes about the flat deposit” into “Search files by meaning”
- ~/Documents/lease-notes.txt containing "Notes on the flat lease: we negotiated the deposit down to two months' rent with the landlord.", indexed so the search reads the question with the model

**Steps** (39)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the flat lease: we negotiated …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the flat lease: we negotiated …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

6. 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

7. 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

8. 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 1.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

13. 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

14. 👁 watched, 2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

15. 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

16. 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

17. 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

18. 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

19. 👁 watched, 3.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

20. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

21. after: type “” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “” into “Search files by meaning”">

22. after: press Backspace on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Backspace on “Search files by meaning”">

23. after: press Control+a on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press Control+a on “Search files by meaning”">

24. after: press Backspace on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press Backspace on “Search files by meaning”">

25. 👁 watched, 0.2 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.2 s after type “notes about the flat deposit” into “Search files by meaning”">

26. 👁 watched, 0.4 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.4 s after type “notes about the flat deposit” into “Search files by meaning”">

27. 👁 watched, 0.6 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.6 s after type “notes about the flat deposit” into “Search files by meaning”">

28. 👁 watched, 0.8 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.8 s after type “notes about the flat deposit” into “Search files by meaning”">

29. 👁 watched, 1.1 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after type “notes about the flat deposit” into “Search files by meaning”">

30. 👁 watched, 1.2 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.2 s after type “notes about the flat deposit” into “Search files by meaning”">

31. 👁 watched, 1.4 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.4 s after type “notes about the flat deposit” into “Search files by meaning”">

32. 👁 watched, 1.7 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.7 s after type “notes about the flat deposit” into “Search files by meaning”">

33. 👁 watched, 1.9 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.9 s after type “notes about the flat deposit” into “Search files by meaning”">

34. 👁 watched, 2.1 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.1 s after type “notes about the flat deposit” into “Search files by meaning”">

35. 👁 watched, 2.3 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.3 s after type “notes about the flat deposit” into “Search files by meaning”">

36. 👁 watched, 2.5 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.5 s after type “notes about the flat deposit” into “Search files by meaning”">

37. 👁 watched, 2.7 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2.7 s after type “notes about the flat deposit” into “Search files by meaning”">

38. 👁 watched, 2.9 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 2.9 s after type “notes about the flat deposit” into “Search files by meaning”">

39. 👁 watched, 3.1 s after type “notes about the flat deposit” into “Search files by meaning”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 3.1 s after type “notes about the flat deposit” into “Search files by meaning”">

**The screen it ended on**, after: type “notes about the flat deposit” into “Search files by meaning”

<img src="final.png" width="512" alt="a search on the way from the hint: the final screen">
