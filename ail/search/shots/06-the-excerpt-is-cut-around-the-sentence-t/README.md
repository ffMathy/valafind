# SearchFiles · the excerpt is cut around the sentence that matches

✅ **Holds.** For "pineapple", the farm.txt excerpt (in the result row and under "Why it matched") reads "…Sentence number 8 talks about the weather … The pineapple harvest failed in June because of the frost. Line 1 lists tractor parts for the workshop. Line 2 lists tractor parts for the workshop.…". It starts with "…Sentence number 8", includes the pineapple sentence and goes on to "Line 2 lists tractor parts".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the excerpt is cut around the sentence that matches
Given the same "farm.txt": eight sentences "Sentence number N talks about the weather in the north of the country
and nothing else." (N from 1 to 8), then the pineapple sentence, then four "Line N lists tractor parts for the
workshop." (N from 1 to 4), all on one line, separated by single spaces
When the user searches for "pineapple"
Then its excerpt starts with "…Sentence number 8" and goes on to the pineapple sentence and "Line 2 lists tractor parts"
```

**Test data**

- typed “Documents/farm.txt” into “Path in the home folder, such as Docume…”
- typed “Sentence number 1 talks about the weath…” into “Contents”
- typed “pineapple” into “Search files by meaning”
- ~/Documents/farm.txt: sentences 1–8 about the weather, the pineapple sentence, then Lines 1–4 about tractor parts, all on one line

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Sentence number 1 talks about the weath…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Sentence number 1 talks about the weath…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”">

7. 👁 watched, 3 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after type “pineapple” into “Search files by meaning”">

8. after: type “pineapple” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “pineapple” into “Search files by meaning”">

9. after: type “” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “” into “Search files by meaning”">

10. 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”">

11. 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”">

12. 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”">

**The screen it ended on**, after: type “pineapple” into “Search files by meaning”

<img src="final.png" width="512" alt="the excerpt is cut around the sentence that matches: the final screen">
