# Pacing · pausing from the launcher's menu holds new files back until the user resumes

✅ **Holds.** Choosing "Pause indexing" in the launcher's menu showed the "Indexing paused — … of your files are searchable" banner with a "Resume" button, and the index panel's state read "Paused by you". I saved ~/Paused/k7q2/held-k7q2.txt about an apple orchard while paused. Searching "apple orchard" for over 30 s did not list it. After pressing "Resume", the panel reached "Up to date" and the same search lists "held-k7q2.txt" (1 result, match 0.79, path ~/Paused/k7q2).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pausing from the launcher's menu holds new files back until the user resumes
Given the user chose "Pause indexing" in the launcher's menu
Then a banner reads "Indexing paused — … of your files are searchable" with a "Resume" button
And the index panel's state reads "Paused by you"
When the user saves "Paused/<id>/held-<id>.txt" about an orchard of apple trees
Then searching for it does not list "held-<id>.txt", even after half a minute
When the user presses "Resume"
Then searching for "apple orchard" lists "held-<id>.txt" once indexing gets to it
```

**Test data**

- typed “Paused/k7q2/held-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on our orchard of apple trees: th…” into “Contents”
- typed “apple orchard” into “Search files by meaning”
- indexing paused from the launcher's Main menu, then resumed with the banner's Resume button
- a text file ~/Paused/k7q2/held-k7q2.txt about an orchard of apple trees (Bramley and Cox), saved while paused

**Steps** (32)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: click “Pause indexing”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Pause indexing”">

3. before: click “Main menu”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Main menu”">

4. 👁 watched, 0.5 s after click “Main menu”<br>
   <img src="step-04.png" width="320" alt="step 4: 👁 watched, 0.5 s after click “Main menu”">

5. 👁 watched, 1.1 s after click “Main menu”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1.1 s after click “Main menu”">

6. 👁 watched, 1.6 s after click “Main menu”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.6 s after click “Main menu”">

7. 👁 watched, click “Pause indexing”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, click “Pause indexing”">

8. before: wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1.5 s">

9. before: type “Paused/k7q2/held-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Paused/k7q2/held-k7q2.txt” into “Path in the home folder, such as Docume…”">

10. before: type “Notes on our orchard of apple trees: th…” into “Contents”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Notes on our orchard of apple trees: th…” into “Contents”">

11. before: click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Run tool”">

12. before: type “apple orchard” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “apple orchard” into “Search files by meaning”">

13. 👁 watched, 4.1 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 4.1 s after type “apple orchard” into “Search files by meaning”">

14. 👁 watched, wait 1 s<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, wait 1 s">

15. 👁 watched, 6.1 s after wait 1 s<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 6.1 s after wait 1 s">

16. before: wait 25 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 25 s">

17. 👁 watched, 5.1 s after wait 25 s<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 5.1 s after wait 25 s">

18. 👁 watched, click “Resume”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, click “Resume”">

19. 👁 watched, 2.5 s after click “Resume”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 2.5 s after click “Resume”">

20. 👁 watched, 5.1 s after click “Resume”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 5.1 s after click “Resume”">

21. 👁 watched, 7.5 s after click “Resume”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 7.5 s after click “Resume”">

22. 👁 watched, wait 30 s<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, wait 30 s">

23. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, type “” into “Search files by meaning”">

24. 👁 watched, 4.1 s after type “” into “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 4.1 s after type “” into “Search files by meaning”">

25. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, press Control+a on “Search files by meaning”">

26. before: press Backspace on “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: before: press Backspace on “Search files by meaning”">

27. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

28. 👁 watched, 4 s after press Backspace on “Search files by meaning”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 4 s after press Backspace on “Search files by meaning”">

29. 👁 watched, type “apple orchard” into “Search files by meaning”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, type “apple orchard” into “Search files by meaning”">

30. 👁 watched, 2.1 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 2.1 s after type “apple orchard” into “Search files by meaning”">

31. 👁 watched, 4.1 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 4.1 s after type “apple orchard” into “Search files by meaning”">

32. 👁 watched, 6.1 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 6.1 s after type “apple orchard” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="pausing from the launcher's menu holds new files back until the user resumes: the final screen">
