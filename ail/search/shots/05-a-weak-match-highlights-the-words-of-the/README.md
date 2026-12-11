# SearchFiles · a weak match highlights the words of the question

✅ **Holds.** Searching "pineapple" lists farm.txt (1 result, score 0.68). Under "Why it matched" only the word "pineapple" has a highlight. "The", "harvest failed in June because of the frost." and the sentences around it are not highlighted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a weak match highlights the words of the question
Given a long file "farm.txt" about the weather, with one sentence "The pineapple harvest failed in June because of the frost."
When the user searches for "pineapple"
Then the word "pineapple" is highlighted, and the words around it are not
```

**Test data**

- typed “Documents/farm.txt” into “Path in the home folder, such as Docume…”
- typed “The weather in the north was cold and w…” into “Contents”
- typed “pineapple” into “Search files by meaning”
- ~/Documents/farm.txt: a 9-sentence text about the weather, including "The pineapple harvest failed in June because of the frost."

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The weather in the north was cold and w…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The weather in the north was cold and w…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “pineapple” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “pineapple” into “Search files by meaning”">

6. after: wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1.5 s">

7. 👁 watched, 1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after type “pineapple” into “Search files by meaning”">

8. 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after type “pineapple” into “Search files by meaning”">

9. 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”">

**The screen it ended on**, after: type “pineapple” into “Search files by meaning”

<img src="final.png" width="512" alt="a weak match highlights the words of the question: the final screen">
