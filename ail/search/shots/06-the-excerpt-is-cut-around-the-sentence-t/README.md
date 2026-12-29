# SearchFiles · the excerpt is cut around the sentence that matches

✅ **Holds.** After searching for "pineapple", farm.txt's excerpt under "Why it matched" reads "…Sentence number 8 talks about the weather in the north of the country and nothing else. The pineapple harvest failed in June because of the frost. Line 1 lists tractor parts for the workshop. Line 2 lists tractor parts for the workshop.…": it starts with "…Sentence number 8" and goes on to the pineapple sentence and "Line 2 lists tractor parts".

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
- ~/Documents/farm.txt, one line: eight weather sentences (N from 1 to 8), the pineapple sentence, then four tractor parts sentences (N from 1 to 4), separated by single spaces

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Sentence number 1 talks about the weath…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Sentence number 1 talks about the weath…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

6. 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”">

7. 👁 watched, 2 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after type “pineapple” into “Search files by meaning”">

8. 👁 watched, 3 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after type “pineapple” into “Search files by meaning”">

9. 👁 watched, 4 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4 s after type “pineapple” into “Search files by meaning”">

**The screen it ended on**, after: type “pineapple” into “Search files by meaning”

<img src="final.png" width="512" alt="the excerpt is cut around the sentence that matches: the final screen">
