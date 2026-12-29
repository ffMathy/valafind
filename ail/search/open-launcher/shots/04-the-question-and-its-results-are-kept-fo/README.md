# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** After searching "apartment deposit", choosing the 2nd result and closing with Esc, one Ctrl+Alt+Space showed the launcher with "apartment deposit" highlighted as selected and the same results (deposit.txt 0.84, apartment.txt 0.81, lease.txt 0.74), with apartment.txt still chosen and in the preview. Typing "r" without clicking the search box then replaced the question: the box now holds only "r".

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

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the apartment on Mi…” into “Contents”
- typed “Documents/apartment.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on renting an apartment: the mont…” into “Contents”
- typed “Documents/deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Letter about the deposit: the landlord …” into “Contents”
- typed “apartment deposit” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “r” into “Keys to hold, such as ctrl+v”
- Documents/lease.txt: a text about a lease agreement for an apartment on Mill Street
- Documents/apartment.txt: notes on renting an apartment
- Documents/deposit.txt: a letter about the landlord returning the deposit
- a search for "apartment deposit" with the 2nd result, apartment.txt, chosen, then closed with Esc

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Lease agreement for the apartment on Mi…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Lease agreement for the apartment on Mi…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: type “Documents/apartment.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/apartment.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Notes on renting an apartment: the mont…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Notes on renting an apartment: the mont…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: type “Documents/deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Documents/deposit.txt” into “Path in the home folder, such as Docume…”">

14. after: type “Letter about the deposit: the landlord …” into “Contents”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Letter about the deposit: the landlord …” into “Contents”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: type “apartment deposit” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “apartment deposit” into “Search files by meaning”">

17. after: wait 2 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 2 s">

18. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: press ArrowDown on “Search files by meaning”">

19. after: press Escape on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press Escape on “Search files by meaning”">

20. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Tap”">

22. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Tap”">

23. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after click “Tap”">

24. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after click “Tap”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. after: type “r” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “r” into “Keys to hold, such as ctrl+v”">

27. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after click “Tap”">

28. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1 s after click “Tap”">

29. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.5 s after click “Tap”">

30. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
