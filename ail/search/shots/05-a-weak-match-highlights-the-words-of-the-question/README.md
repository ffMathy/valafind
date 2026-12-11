# SearchFiles · a weak match highlights the words of the question

✅ **Holds.** Searching "pineapple" listed farm.txt (0.68) under "Best matches by meaning". Under "Why it matched", only the single word "pineapple" is highlighted; "The", "harvest failed in June because of the frost." and the rest of the excerpt are not.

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
- typed “The weather in the north of the country…” into “Contents”
- typed “pineapple” into “Search files by meaning”
- ~/Documents/farm.txt: a weather text of 9 sentences, including "The pineapple harvest failed in June because of the frost."

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The weather in the north of the country…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The weather in the north of the country…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “pineapple” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “pineapple” into “Search files by meaning”">

5. 👁 watched, 1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after type “pineapple” into “Search files by meaning”">

6. 👁 watched, 2 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after type “pineapple” into “Search files by meaning”">

7. 👁 watched, 3 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after type “pineapple” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a weak match highlights the words of the question: the final screen">
