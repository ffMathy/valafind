# SearchFiles · a weak match highlights the words of the question

✅ **Holds.** Searching "pineapple" lists farm.txt (0.65). Under "Why it matched" only the word "pineapple" in "The pineapple harvest failed in June because of the frost." has the light-blue highlight. The surrounding words ("The", "harvest failed in June…", "chilly.") are not highlighted.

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
- typed “The weather in the north was cold this …” into “Contents”
- typed “pineapple” into “Search files by meaning”
- ~/Documents/farm.txt: ten sentences about the weather through the year, including "The pineapple harvest failed in June because of the frost."

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The weather in the north was cold this …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The weather in the north was cold this …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “pineapple” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “pineapple” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a weak match highlights the words of the question: the final screen">
